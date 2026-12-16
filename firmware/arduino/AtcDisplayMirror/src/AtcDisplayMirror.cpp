// AtcDisplayMirror.cpp - see AtcDisplayMirror.h.
#include "AtcDisplayMirror.h"

#include <stdlib.h>
#include <string.h>

using atc_mirror::MessageType;

const size_t AtcDisplayMirror::kEsp32UdpMaxPacket;
const size_t AtcDisplayMirror::kUdpMaxDatagram;
const size_t AtcDisplayMirror::kDefaultCallbackHeapLimit;

namespace {

// Pixels converted per step of sendColorFrame (128 bytes on the stack).
const size_t kPixelChunk = 64;

}  // namespace

AtcDisplayMirror::AtcDisplayMirror()
    : _sink(SinkNone),
      _stream(nullptr),
      _udp(nullptr),
      _ip(),
      _port(0),
      _udpMaxPacket(kEsp32UdpMaxPacket),
      _callback(),
      _checkedCallback(),
      _buffer(nullptr),
      _capacity(0),
      _ownsBuffer(false),
      _heapLimit(0),
      _used(0),
      _flags(0),
      _failed(0) {}

AtcDisplayMirror::~AtcDisplayMirror() {
  releaseHeap();
}

void AtcDisplayMirror::begin(Stream& stream) {
  end();
  _stream = &stream;
  _sink = SinkStream;
}

void AtcDisplayMirror::begin(UDP& udp, const IPAddress& ip, uint16_t port, size_t maxPacket) {
  end();
  _udp = &udp;
  _ip = ip;
  _port = port;
  _udpMaxPacket = maxPacket > kUdpMaxDatagram ? kUdpMaxDatagram : maxPacket;
  _sink = SinkUdp;
}

void AtcDisplayMirror::begin(PacketCallback callback, size_t heapLimit) {
  end();
  _callback = callback;
  _heapLimit = heapLimit;
  _ownsBuffer = true;
  _sink = SinkCallback;
}

void AtcDisplayMirror::begin(PacketCallback callback, uint8_t* buffer, size_t capacity) {
  end();
  _callback = callback;
  _buffer = buffer;
  _capacity = buffer != nullptr ? capacity : 0;
  _ownsBuffer = false;
  _sink = SinkCallback;
}

void AtcDisplayMirror::begin(CheckedPacketCallback callback, size_t heapLimit) {
  begin(PacketCallback(), heapLimit);
  _checkedCallback = callback;
}

void AtcDisplayMirror::begin(CheckedPacketCallback callback, uint8_t* buffer, size_t capacity) {
  begin(PacketCallback(), buffer, capacity);
  _checkedCallback = callback;
}

void AtcDisplayMirror::end() {
  releaseHeap();
  _sink = SinkNone;
  _stream = nullptr;
  _udp = nullptr;
  _callback = PacketCallback();
  _checkedCallback = CheckedPacketCallback();
  _buffer = nullptr;
  _capacity = 0;
  _ownsBuffer = false;
  _failed = 0;
}

void AtcDisplayMirror::releaseHeap() {
  if (_ownsBuffer && _buffer != nullptr) {
    free(_buffer);
  }
  if (_ownsBuffer) {
    _buffer = nullptr;
    _capacity = 0;
  }
}

bool AtcDisplayMirror::fail() {
  ++_failed;
  return false;
}

bool AtcDisplayMirror::describe(uint8_t displayId, uint8_t kind, uint8_t chip, uint16_t width, uint16_t height,
                                const char* name) {
  uint8_t head[6];
  head[0] = kind;
  head[1] = chip;
  atc_mirror::encodeFrameSize(width, height, head + 2);
  size_t nameLength = name != nullptr ? strlen(name) : 0;
  Part parts[2] = {{head, sizeof(head), nullptr, false, 0, 0},
                   {reinterpret_cast<const uint8_t*>(name), nameLength, nullptr, false, 0, 0}};
  return sendParts(displayId, MessageType::Describe, parts, 2);
}

bool AtcDisplayMirror::sendMonoFrame(uint8_t displayId, const uint8_t* pages, uint16_t width, uint16_t height) {
  uint64_t bytes = atc_mirror::monoFrameBytes(width, height);
  if (pages == nullptr || width == 0 || height == 0 || bytes + 4 > atc_mirror::kMaxFramePayload) {
    return fail();
  }
  uint8_t size[4];
  atc_mirror::encodeFrameSize(width, height, size);
  Part parts[2] = {{size, sizeof(size), nullptr, false, 0, 0},
                   {pages, static_cast<size_t>(bytes), nullptr, false, 0, 0}};
  return sendParts(displayId, MessageType::MonoFrame, parts, 2);
}

bool AtcDisplayMirror::sendColorFrame(uint8_t displayId, const uint16_t* pixels, uint16_t width, uint16_t height,
                                      bool pixelsAreBigEndian) {
  uint64_t bytes = atc_mirror::colorFrameBytes(width, height);
  if (pixels == nullptr || width == 0 || height == 0 || bytes + 4 > atc_mirror::kMaxFramePayload) {
    return fail();
  }
  uint8_t size[4];
  atc_mirror::encodeFrameSize(width, height, size);
  Part parts[2] = {{size, sizeof(size), nullptr, false, 0, 0},
                   {nullptr, static_cast<size_t>(bytes / 2), pixels, pixelsAreBigEndian, 0, 0}};
  return sendParts(displayId, MessageType::ColorFrame, parts, 2);
}

bool AtcDisplayMirror::sendColorRectangle(uint8_t displayId, uint16_t x, uint16_t y, uint16_t width, uint16_t height,
                                          const uint16_t* pixels, bool pixelsAreBigEndian, size_t stride) {
  if (stride == 0) {
    stride = width;
  }
  if (pixels == nullptr || width == 0 || height == 0 || stride < width ||
      static_cast<uint32_t>(x) + width > 65536UL || static_cast<uint32_t>(y) + height > 65536UL) {
    return fail();
  }
  size_t perPacket = atc_mirror::rectanglePixelsPerPacket(maxPacketSize());
  if (perPacket == 0) {
    return fail();
  }

  // Bands of whole rows when a row fits a packet.
  size_t rowsPerPacket = perPacket / width;
  if (rowsPerPacket > 0) {
    for (uint32_t row = 0; row < height; row += static_cast<uint32_t>(rowsPerPacket)) {
      uint32_t rows = height - row < rowsPerPacket ? height - row : static_cast<uint32_t>(rowsPerPacket);
      if (!sendRectanglePiece(displayId, x, static_cast<uint16_t>(y + row), width, static_cast<uint16_t>(rows),
                              pixels + row * stride, pixelsAreBigEndian, stride)) {
        return false;
      }
    }
    return true;
  }

  // Otherwise each row in pieces from left to right.
  for (uint32_t row = 0; row < height; ++row) {
    for (uint32_t column = 0; column < width; column += static_cast<uint32_t>(perPacket)) {
      uint32_t count = width - column < perPacket ? width - column : static_cast<uint32_t>(perPacket);
      if (!sendRectanglePiece(displayId, static_cast<uint16_t>(x + column), static_cast<uint16_t>(y + row),
                              static_cast<uint16_t>(count), 1, pixels + row * stride + column, pixelsAreBigEndian,
                              stride)) {
        return false;
      }
    }
  }
  return true;
}

bool AtcDisplayMirror::sendRectanglePiece(uint8_t displayId, uint16_t x, uint16_t y, uint16_t width, uint16_t height,
                                          const uint16_t* pixels, bool pixelsAreBigEndian, size_t stride) {
  uint8_t place[8];
  atc_mirror::encodeRectangle(x, y, width, height, place);
  Part parts[2] = {{place, sizeof(place), nullptr, false, 0, 0},
                   {nullptr, width, pixels, pixelsAreBigEndian, height, stride}};
  return sendParts(displayId, MessageType::ColorRectangle, parts, 2);
}

bool AtcDisplayMirror::sendGrayArea(uint8_t displayId, uint16_t x, uint16_t y, uint16_t width, uint16_t height,
                                    const uint8_t* levels, size_t stride) {
  size_t rowBytes = (static_cast<size_t>(width) + 1U) / 2U;
  if (stride == 0) {
    stride = rowBytes;
  }
  if (levels == nullptr || width == 0 || height == 0 || stride < rowBytes ||
      static_cast<uint32_t>(x) + width > 65536UL || static_cast<uint32_t>(y) + height > 65536UL) {
    return fail();
  }
  size_t perPacket = atc_mirror::grayAreaBytesPerPacket(maxPacketSize());
  if (perPacket == 0) {
    return fail();
  }

  // Bands of whole rows when a row fits a packet.
  size_t rowsPerPacket = perPacket / rowBytes;
  if (rowsPerPacket > 0) {
    for (uint32_t row = 0; row < height; row += static_cast<uint32_t>(rowsPerPacket)) {
      uint32_t rows = height - row < rowsPerPacket ? height - row : static_cast<uint32_t>(rowsPerPacket);
      if (!sendGrayPiece(displayId, x, static_cast<uint16_t>(y + row), width, static_cast<uint16_t>(rows),
                         levels + row * stride, stride)) {
        return false;
      }
    }
    return true;
  }

  // Otherwise each row in pieces from left to right, each starting on a whole byte of the row.
  size_t perPiece = perPacket * 2U;
  for (uint32_t row = 0; row < height; ++row) {
    for (uint32_t column = 0; column < width; column += static_cast<uint32_t>(perPiece)) {
      uint32_t count = width - column < perPiece ? width - column : static_cast<uint32_t>(perPiece);
      if (!sendGrayPiece(displayId, static_cast<uint16_t>(x + column), static_cast<uint16_t>(y + row),
                         static_cast<uint16_t>(count), 1, levels + row * stride + column / 2U, stride)) {
        return false;
      }
    }
  }
  return true;
}

bool AtcDisplayMirror::sendGrayPiece(uint8_t displayId, uint16_t x, uint16_t y, uint16_t width, uint16_t height,
                                     const uint8_t* levels, size_t stride) {
  uint8_t place[8];
  atc_mirror::encodeRectangle(x, y, width, height, place);
  Part parts[2] = {{place, sizeof(place), nullptr, false, 0, 0},
                   {levels, (static_cast<size_t>(width) + 1U) / 2U, nullptr, false, height, stride}};
  return sendParts(displayId, MessageType::GrayArea, parts, 2);
}

size_t AtcDisplayMirror::maxPacketSize() const {
  switch (_sink) {
    case SinkStream:
      return atc_mirror::packetSize(atc_mirror::kMaxFramePayload);
    case SinkUdp:
      return _udpMaxPacket;
    case SinkCallback:
      return _ownsBuffer ? _heapLimit : _capacity;
    default:
      return 0;
  }
}

bool AtcDisplayMirror::sendEPaperFrame(uint8_t displayId, const uint8_t* blackPlane, const uint8_t* redPlane,
                                       uint16_t width, uint16_t height, bool partial) {
  uint64_t plane = atc_mirror::epaperPlaneBytes(width, height);
  uint64_t planes = redPlane != nullptr ? 2 : 1;
  if (blackPlane == nullptr || width == 0 || height == 0 || 6 + planes * plane > atc_mirror::kMaxFramePayload) {
    return fail();
  }
  uint8_t head[5];
  atc_mirror::encodeFrameSize(width, height, head);
  head[4] = static_cast<uint8_t>(planes);
  uint8_t refresh = partial ? atc_mirror::RefreshKind::Partial : atc_mirror::RefreshKind::Full;
  Part parts[4] = {{head, sizeof(head), nullptr, false, 0, 0},
                   {blackPlane, static_cast<size_t>(plane), nullptr, false, 0, 0},
                   {redPlane, redPlane != nullptr ? static_cast<size_t>(plane) : 0, nullptr, false, 0, 0},
                   {&refresh, 1, nullptr, false, 0, 0}};
  return sendParts(displayId, MessageType::EPaperFrame, parts, 4);
}

bool AtcDisplayMirror::sendCommands(uint8_t displayId, const uint8_t* bytes, size_t length) {
  return sendRaw(displayId, MessageType::Commands, bytes, length);
}

bool AtcDisplayMirror::sendData(uint8_t displayId, const uint8_t* bytes, size_t length) {
  return sendRaw(displayId, MessageType::Data, bytes, length);
}

bool AtcDisplayMirror::sendI2cWrite(uint8_t displayId, uint8_t address7, const uint8_t* bytes, size_t length) {
  if (bytes == nullptr && length != 0) {
    return fail();
  }
  uint8_t address = static_cast<uint8_t>(address7 & 0x7F);
  Part parts[2] = {{&address, 1, nullptr, false, 0, 0}, {bytes, length, nullptr, false, 0, 0}};
  return sendParts(displayId, MessageType::I2cWrite, parts, 2);
}

bool AtcDisplayMirror::sendReset(uint8_t displayId) {
  return sendRaw(displayId, MessageType::Reset, nullptr, 0);
}

bool AtcDisplayMirror::sendLatch(uint8_t displayId, const uint8_t* bytes, size_t length) {
  return sendRaw(displayId, MessageType::Latch, bytes, length);
}

bool AtcDisplayMirror::sendRaw(uint8_t displayId, uint8_t type, const uint8_t* payload, size_t length) {
  if (payload == nullptr && length != 0) {
    return fail();
  }
  Part part = {payload, length, nullptr, false, 0, 0};
  return sendParts(displayId, type, &part, 1);
}

bool AtcDisplayMirror::sendParts(uint8_t displayId, uint8_t type, const Part* parts, size_t count) {
  if (_sink == SinkNone) {
    return fail();
  }
  uint64_t payloadLength = 0;
  for (size_t i = 0; i < count; ++i) {
    uint64_t rows = parts[i].rows == 0 ? 1 : parts[i].rows;
    payloadLength += parts[i].pixels != nullptr ? 2ULL * parts[i].length * rows
                                                : static_cast<uint64_t>(parts[i].length) * rows;
  }
  if (payloadLength > atc_mirror::maxPayload(type)) {
    return fail();
  }
  size_t length = static_cast<size_t>(payloadLength);
  if (!openPacket(atc_mirror::packetSize(length))) {
    return fail();
  }

  uint8_t header[atc_mirror::kHeaderSize];
  atc_mirror::encodeHeader(displayId, type, static_cast<uint32_t>(length), header, _flags);
  uint16_t crc = atc_mirror::headerCrc(header);
  bool ok = put(header, sizeof(header));

  for (size_t i = 0; ok && i < count; ++i) {
    const Part& part = parts[i];
    if (part.pixels == nullptr) {
      if (part.length == 0) {
        continue;
      }
      // Bytes: one row, or `rows` rows of `length` bytes, `stride` bytes apart (an area of a 4-bit canvas).
      size_t dataRows = part.rows == 0 ? 1 : part.rows;
      for (size_t row = 0; ok && row < dataRows; ++row) {
        const uint8_t* rowData = part.data + row * part.stride;
        crc = atc_mirror::crcUpdate(crc, rowData, part.length);
        ok = put(rowData, part.length);
      }
      continue;
    }
    uint8_t chunk[2 * kPixelChunk];
    size_t rows = part.rows == 0 ? 1 : part.rows;
    for (size_t row = 0; ok && row < rows; ++row) {
      const uint16_t* rowPixels = part.pixels + row * part.stride;
      for (size_t done = 0; ok && done < part.length; done += kPixelChunk) {
        size_t n = part.length - done < kPixelChunk ? part.length - done : kPixelChunk;
        atc_mirror::rgb565ToWire(rowPixels + done, n, part.pixelsAreBigEndian, chunk);
        crc = atc_mirror::crcUpdate(crc, chunk, 2 * n);
        ok = put(chunk, 2 * n);
      }
    }
  }

  if (ok) {
    uint8_t tail[atc_mirror::kCrcSize];
    atc_mirror::encodeCrc(crc, tail);
    ok = put(tail, sizeof(tail));
  }
  // A failed packet is not closed: no UDP datagram and no callback for a partial packet. A Stream may already
  // carry part of it; the receiver drops it after its partial-packet timeout or on the next magic.
  if (!ok || !closePacket()) {
    return fail();
  }
  return true;
}

bool AtcDisplayMirror::openPacket(size_t packetSize) {
  switch (_sink) {
    case SinkStream:
      return _stream != nullptr;
    case SinkUdp:
      if (_udp == nullptr || packetSize > _udpMaxPacket) {
        return false;
      }
      return _udp->beginPacket(_ip, _port) == 1;
    case SinkCallback:
      if (!_callback && !_checkedCallback) {
        return false;
      }
      if (packetSize > _capacity) {
        if (!_ownsBuffer || packetSize > _heapLimit) {
          return false;
        }
        free(_buffer);
        _buffer = static_cast<uint8_t*>(malloc(packetSize));
        _capacity = _buffer != nullptr ? packetSize : 0;
        if (_buffer == nullptr) {
          return false;
        }
      }
      _used = 0;
      return true;
    default:
      return false;
  }
}

bool AtcDisplayMirror::put(const uint8_t* bytes, size_t length) {
  switch (_sink) {
    case SinkStream:
      return _stream->write(bytes, length) == length;
    case SinkUdp:
      return _udp->write(bytes, length) == length;
    case SinkCallback:
      if (length > _capacity - _used) {
        return false;
      }
      memcpy(_buffer + _used, bytes, length);
      _used += length;
      return true;
    default:
      return false;
  }
}

bool AtcDisplayMirror::closePacket() {
  switch (_sink) {
    case SinkStream:
      return true;
    case SinkUdp:
      return _udp->endPacket() == 1;
    case SinkCallback:
      if (_checkedCallback) {
        return _checkedCallback(_buffer, _used);
      }
      _callback(_buffer, _used);
      return true;
    default:
      return false;
  }
}
