// Host test of the sinks and the U8g2 tee: AtcDisplayMirror.cpp and AtcU8g2Tee.h built on a PC against the stub
// Arduino and U8x8 headers in stub/. Packets are checked against the golden vectors (vectors.h). See README.md.
#include <cstdio>
#include <vector>

#include "AtcDisplayMirror.h"
#include "AtcU8g2Tee.h"
#include "vectors.h"

static int failures = 0;
static void check(bool ok, const char* what) {
  if (!ok) {
    ++failures;
    std::printf("FAIL %s\n", what);
  }
}

// Fakes for the U8g2 procedures the tee references: the byte procedures log every call.
static std::vector<int> busLog;
extern "C" uint8_t fakeBus(u8x8_t*, uint8_t msg, uint8_t arg_int, void* arg_ptr) {
  busLog.push_back(msg);
  if (msg == U8X8_MSG_BYTE_SEND) {
    for (int i = 0; i < arg_int; ++i) busLog.push_back(1000 + static_cast<const uint8_t*>(arg_ptr)[i]);
  }
  return 1;
}
extern "C" uint8_t u8x8_byte_arduino_hw_i2c(u8x8_t* a, uint8_t b, uint8_t c, void* d) { return fakeBus(a, b, c, d); }
extern "C" uint8_t u8x8_byte_arduino_2nd_hw_i2c(u8x8_t* a, uint8_t b, uint8_t c, void* d) { return fakeBus(a, b, c, d); }
extern "C" uint8_t u8x8_byte_arduino_sw_i2c(u8x8_t* a, uint8_t b, uint8_t c, void* d) { return fakeBus(a, b, c, d); }
extern "C" uint8_t u8x8_byte_arduino_hw_spi(u8x8_t* a, uint8_t b, uint8_t c, void* d) { return fakeBus(a, b, c, d); }
extern "C" uint8_t u8x8_byte_sw_i2c(u8x8_t* a, uint8_t b, uint8_t c, void* d) { return fakeBus(a, b, c, d); }
extern "C" uint8_t u8x8_cad_st7920_spi(u8x8_t*, uint8_t, uint8_t, void*) { return 1; }
extern "C" uint8_t u8x8_cad_001(u8x8_t*, uint8_t, uint8_t, void*) { return 1; }
extern "C" uint8_t u8x8_d_max7219_64x8(u8x8_t*, uint8_t, uint8_t, void*) { return 1; }
extern "C" uint8_t u8x8_d_max7219_32x8(u8x8_t*, uint8_t, uint8_t, void*) { return 1; }
extern "C" uint8_t u8x8_d_max7219_16x16(u8x8_t*, uint8_t, uint8_t, void*) { return 1; }
extern "C" uint8_t u8x8_d_max7219_8x8(u8x8_t*, uint8_t, uint8_t, void*) { return 1; }
extern "C" uint8_t u8x8_d_ssd1306(u8x8_t*, uint8_t, uint8_t, void*) { return 1; }

// The calls U8g2's u8x8_byte_* helpers make (u8x8_byte.c).
static void sendByte(u8x8_t* u, uint8_t b) { u->byte_cb(u, U8X8_MSG_BYTE_SEND, 1, &b); }
static void sendBytes(u8x8_t* u, uint8_t n, const uint8_t* p) { u->byte_cb(u, U8X8_MSG_BYTE_SEND, n, (void*)p); }
static void setDc(u8x8_t* u, uint8_t dc) { u->byte_cb(u, U8X8_MSG_BYTE_SET_DC, dc, nullptr); }
static void start(u8x8_t* u) { u->byte_cb(u, U8X8_MSG_BYTE_START_TRANSFER, 0, nullptr); }
static void stop(u8x8_t* u) { u->byte_cb(u, U8X8_MSG_BYTE_END_TRANSFER, 0, nullptr); }

class FakeStream : public Stream {
 public:
  std::vector<uint8_t> bytes;
  size_t write(uint8_t b) override { bytes.push_back(b); return 1; }
  int available() override { return 0; }
};

class FakeUdp : public UDP {
 public:
  std::vector<std::vector<uint8_t> > datagrams;
  std::vector<uint8_t> current;
  int beginPacket(IPAddress, uint16_t) override { current.clear(); return 1; }
  int endPacket() override { datagrams.push_back(current); return 1; }
  size_t write(uint8_t b) override { current.push_back(b); return 1; }
  size_t write(const uint8_t* b, size_t n) override { current.insert(current.end(), b, b + n); return n; }
  int available() override { return 0; }
};

static bool checkedFn(const uint8_t*, size_t) { return false; }
static std::vector<std::vector<uint8_t> > packets;
static void collect(const uint8_t* p, size_t n) { packets.push_back(std::vector<uint8_t>(p, p + n)); }

static bool samePacket(const std::vector<uint8_t>& got, uint8_t id, uint8_t type, const uint8_t* payload, size_t n) {
  uint8_t expected[2048];
  size_t len = atc_mirror::encode(id, type, payload, n, expected, sizeof(expected));
  return len == got.size() && std::memcmp(expected, got.data(), len) == 0;
}

static const GoldenVector& vec(const char* name) {
  for (size_t i = 0; i < kVectorCount; ++i) if (std::strcmp(kVectors[i].name, name) == 0) return kVectors[i];
  return kVectors[0];
}

static bool streamEquals(FakeStream& s, const GoldenVector& v) {
  bool ok = s.bytes.size() == v.packetLength && std::memcmp(s.bytes.data(), v.packet, v.packetLength) == 0;
  s.bytes.clear();
  return ok;
}

// One ColorRectangle packet read back: its place and size, false when it is not a whole, valid rectangle packet.
struct Rect {
  uint16_t x, y, width, height;
};
static uint16_t u16(const uint8_t* p) { return static_cast<uint16_t>(p[0] | (p[1] << 8)); }
static bool readRect(const std::vector<uint8_t>& p, Rect& r) {
  if (p.size() < atc_mirror::kRectangleOverhead || p[0] != 0xA7 || p[1] != 0xC0 || p[4] != 0x13) return false;
  uint32_t length = static_cast<uint32_t>(p[6] | (p[7] << 8) | (p[8] << 16) | (static_cast<uint32_t>(p[9]) << 24));
  if (length != p.size() - atc_mirror::kPacketOverhead) return false;
  if (atc_mirror::crc16(p.data() + 2, p.size() - 4) != u16(p.data() + p.size() - 2)) return false;
  r.x = u16(&p[10]); r.y = u16(&p[12]); r.width = u16(&p[14]); r.height = u16(&p[16]);
  return length == 8 + 2u * r.width * r.height;
}

// Paints the rectangles into a canvas of native values as a receiver does; false for a packet that is not one.
static bool paint(const std::vector<std::vector<uint8_t> >& list, std::vector<uint16_t>& canvas, size_t canvasWidth) {
  for (size_t i = 0; i < list.size(); ++i) {
    Rect r;
    if (!readRect(list[i], r)) return false;
    const uint8_t* px = &list[i][18];
    for (size_t row = 0; row < r.height; ++row) {
      for (size_t col = 0; col < r.width; ++col, px += 2) {
        canvas[(r.y + row) * canvasWidth + r.x + col] = static_cast<uint16_t>((px[0] << 8) | px[1]);
      }
    }
  }
  return true;
}

// One GrayArea packet read back: its place and size, false when it is not a whole, valid grey area packet.
static bool readGray(const std::vector<uint8_t>& p, Rect& r) {
  if (p.size() < atc_mirror::kRectangleOverhead || p[0] != 0xA7 || p[1] != 0xC0 || p[4] != 0x14) return false;
  uint32_t length = static_cast<uint32_t>(p[6] | (p[7] << 8) | (p[8] << 16) | (static_cast<uint32_t>(p[9]) << 24));
  if (length != p.size() - atc_mirror::kPacketOverhead) return false;
  if (atc_mirror::crc16(p.data() + 2, p.size() - 4) != u16(p.data() + p.size() - 2)) return false;
  r.x = u16(&p[10]); r.y = u16(&p[12]); r.width = u16(&p[14]); r.height = u16(&p[16]);
  return length == 8 + ((r.width + 1u) / 2u) * r.height;
}

// Paints grey areas into a canvas of one level per pixel as a receiver does; false for a packet that is not one.
static bool paintGray(const std::vector<std::vector<uint8_t> >& list, std::vector<uint8_t>& canvas, size_t canvasWidth) {
  for (size_t i = 0; i < list.size(); ++i) {
    Rect r;
    if (!readGray(list[i], r)) return false;
    const uint8_t* levels = &list[i][18];
    size_t rowBytes = (r.width + 1u) / 2u;
    for (size_t row = 0; row < r.height; ++row) {
      for (size_t col = 0; col < r.width; ++col) {
        uint8_t b = levels[row * rowBytes + col / 2];
        canvas[(r.y + row) * canvasWidth + r.x + col] = static_cast<uint8_t>(col % 2 == 0 ? b >> 4 : b & 0x0F);
      }
    }
  }
  return true;
}

// The level of pixel (x, y) of packed rows of `rowBytes` bytes, the left pixel in the high nibble.
static uint8_t levelAt(const uint8_t* packed, size_t rowBytes, size_t x, size_t y) {
  uint8_t b = packed[y * rowBytes + x / 2];
  return static_cast<uint8_t>(x % 2 == 0 ? b >> 4 : b & 0x0F);
}

int main() {
  AtcDisplayMirror mirror;
  FakeStream stream;
  mirror.begin(stream);

  check(mirror.describe(0, atc_mirror::DisplayKind::MonoOled, atc_mirror::Chip::Ssd1306, 128, 64, "OLED") &&
            streamEquals(stream, vec("describe-oled-128x64-ssd1306")), "describe");
  check(mirror.describe(3, 7, 0x50, 128, 64, "\xC3\x86\xC3\x98\xC3\x85") &&
            streamEquals(stream, vec("describe-non-ascii-name")), "describe non-ascii");
  const GoldenVector& mono = vec("mono-frame-8x8");
  check(mirror.sendMonoFrame(0, mono.payload + 4, 8, 8) && streamEquals(stream, mono), "mono");
  const uint16_t px[4] = {0xF800, 0x07E0, 0x001F, 0xFFFF};
  check(mirror.sendColorFrame(1, px, 2, 2, false) && streamEquals(stream, vec("color-frame-2x2")), "color native");
  uint16_t pxBe[4];
  std::memcpy(pxBe, vec("color-frame-2x2").payload + 4, 8);
  check(mirror.sendColorFrame(1, pxBe, 2, 2, true) && streamEquals(stream, vec("color-frame-2x2")), "color BE");
  const GoldenVector& ep2 = vec("epaper-frame-8x2-two-planes-partial");
  check(mirror.sendEPaperFrame(2, ep2.payload + 5, ep2.payload + 7, 8, 2, true) && streamEquals(stream, ep2), "epaper 2");
  const GoldenVector& ep1 = vec("epaper-frame-8x2-one-plane-full");
  check(mirror.sendEPaperFrame(2, ep1.payload + 5, nullptr, 8, 2, false) && streamEquals(stream, ep1), "epaper 1");
  const GoldenVector& cmd = vec("commands");
  check(mirror.sendCommands(0, cmd.payload, cmd.payloadLength) && streamEquals(stream, cmd), "commands");
  const GoldenVector& dat = vec("data");
  check(mirror.sendData(0, dat.payload, dat.payloadLength) && streamEquals(stream, dat), "data");
  const GoldenVector& i2c = vec("i2c-write-0x3c");
  check(mirror.sendI2cWrite(0, 0x3C, i2c.payload + 1, i2c.payloadLength - 1) && streamEquals(stream, i2c), "i2c");
  check(mirror.sendReset(0) && streamEquals(stream, vec("reset-empty")), "reset");
  const GoldenVector& latch = vec("latch-4-bytes");
  check(mirror.sendLatch(4, latch.payload, latch.payloadLength) && streamEquals(stream, latch), "latch");
  mirror.setFlags(0x80);
  check(mirror.sendCommands(255, vec("commands-display-255-flags-0x80").payload, 1) &&
            streamEquals(stream, vec("commands-display-255-flags-0x80")), "flags");
  mirror.setFlags(0);
  // Colour frame bigger than one 64-pixel chunk: 10 x 10 native values.
  {
    uint16_t big[100];
    uint8_t payload[4 + 200];
    atc_mirror::encodeFrameSize(10, 10, payload);
    for (int i = 0; i < 100; ++i) {
      big[i] = static_cast<uint16_t>(i * 653);
      payload[4 + 2 * i] = static_cast<uint8_t>(big[i] >> 8);
      payload[5 + 2 * i] = static_cast<uint8_t>(big[i] & 0xFF);
    }
    check(mirror.sendColorFrame(9, big, 10, 10, false), "color 10x10 sent");
    std::vector<uint8_t> got = stream.bytes;
    stream.bytes.clear();
    check(samePacket(got, 9, atc_mirror::MessageType::ColorFrame, payload, sizeof(payload)), "color 10x10 bytes");
  }
  check(!mirror.sendMonoFrame(0, nullptr, 8, 8) && !mirror.sendMonoFrame(0, mono.payload, 0, 8), "bad args refused");
  check(stream.bytes.empty(), "nothing written for refused frames");

  // UDP: one datagram per packet, more than 1460 bytes refused.
  FakeUdp udp;
  mirror.begin(udp, IPAddress(192, 168, 1, 2), 5556);
  static uint8_t zeros[2000];
  check(mirror.sendData(0, zeros, 1448), "1460-byte packet fits");
  check(!mirror.sendData(0, zeros, 1449), "1461-byte packet refused");
  check(udp.datagrams.size() == 1 && udp.datagrams[0].size() == 1460, "one datagram of 1460 bytes");

  // Callback sink with heap buffer and with a caller buffer.
  mirror.begin(collect);
  check(mirror.sendLatch(4, latch.payload, latch.payloadLength), "callback latch");
  check(packets.size() == 1 && samePacket(packets[0], 4, 0x24, latch.payload, 4), "callback bytes");
  packets.clear();
  uint8_t small[20];
  mirror.begin(collect, small, sizeof(small));
  check(mirror.sendLatch(4, latch.payload, 4) && packets.size() == 1, "caller buffer fits 16 bytes");
  check(!mirror.sendData(0, zeros, 9) && packets.size() == 1, "caller buffer refuses 21 bytes");
  check(mirror.failedPackets() == 1, "failedPackets counts");
  packets.clear();

  // ColorRectangle: the vector on a Stream, native and big-endian memory.
  {
    mirror.begin(stream);
    const uint16_t rgb[2] = {0xF800, 0x07E0};
    const GoldenVector& rectangle = vec("color-rectangle-2x1-at-1-2");
    check(mirror.sendColorRectangle(1, 1, 2, 2, 1, rgb, false) && streamEquals(stream, rectangle), "rectangle native");
    uint16_t rgbBe[2];
    std::memcpy(rgbBe, rectangle.payload + 8, 4);
    check(mirror.sendColorRectangle(1, 1, 2, 2, 1, rgbBe, true) && streamEquals(stream, rectangle), "rectangle BE");

    // A Stream takes a whole 320 x 240 area as one packet.
    static uint16_t area[320 * 240];
    for (size_t i = 0; i < 320 * 240; ++i) area[i] = static_cast<uint16_t>(i * 2654435761UL >> 16);
    check(mirror.sendColorRectangle(0, 0, 0, 320, 240, area, false), "stream area sent");
    check(stream.bytes.size() == atc_mirror::kRectangleOverhead + 320 * 240 * 2, "stream area is one packet");
    stream.bytes.clear();

    // An LVGL flush area over UDP: bands of 2 rows of 320 (720 pixels fit 1460 bytes), 120 datagrams.
    FakeUdp areaUdp;
    mirror.begin(areaUdp, IPAddress(192, 168, 1, 2), 5556);
    check(mirror.sendColorRectangle(0, 0, 0, 320, 240, area, false), "udp area sent");
    check(areaUdp.datagrams.size() == 120, "udp area in 120 datagrams");
    bool fits = true;
    for (size_t i = 0; i < areaUdp.datagrams.size(); ++i) fits = fits && areaUdp.datagrams[i].size() <= 1460;
    check(fits, "every datagram within 1460 bytes");
    Rect second;
    check(readRect(areaUdp.datagrams[1], second) && second.x == 0 && second.y == 2 && second.width == 320 &&
              second.height == 2, "second band at row 2");
    std::vector<uint16_t> canvas(320 * 240, 0);
    check(paint(areaUdp.datagrams, canvas, 320) && std::memcmp(canvas.data(), area, sizeof(area)) == 0,
          "udp bands rebuild the area");

    // A row wider than a packet: 12 pixels per 44-byte datagram, a 30 x 3 rectangle at (5, 7) in 9 pieces.
    FakeUdp narrowUdp;
    mirror.begin(narrowUdp, IPAddress(192, 168, 1, 2), 5556, atc_mirror::kRectangleOverhead + 2 * 12);
    uint16_t wide[30 * 3];
    for (size_t i = 0; i < 90; ++i) wide[i] = static_cast<uint16_t>(0x1000 + i);
    check(mirror.sendColorRectangle(0, 5, 7, 30, 3, wide, false), "wide rows sent");
    check(narrowUdp.datagrams.size() == 9, "wide rows in 9 pieces");
    Rect a, b, c;
    check(readRect(narrowUdp.datagrams[0], a) && readRect(narrowUdp.datagrams[1], b) &&
              readRect(narrowUdp.datagrams[2], c) && a.x == 5 && a.width == 12 && b.x == 17 && b.width == 12 &&
              c.x == 29 && c.width == 6 && a.y == 7 && c.y == 7 && a.height == 1,
          "a row in pieces from left to right");
    std::vector<uint16_t> wideCanvas(40 * 10, 0);
    bool placed = paint(narrowUdp.datagrams, wideCanvas, 40);
    for (size_t row = 0; row < 3; ++row) {
      placed = placed && std::memcmp(&wideCanvas[(7 + row) * 40 + 5], &wide[row * 30], 60) == 0;
    }
    check(placed, "pieces rebuild the rows");

    // A rectangle inside a larger canvas: stride = the canvas width, the pointer at the top-left pixel.
    mirror.begin(stream);
    uint16_t sprite[6 * 4];
    for (size_t i = 0; i < 24; ++i) sprite[i] = static_cast<uint16_t>(0x2000 + i);
    check(mirror.sendColorRectangle(3, 1, 1, 3, 2, sprite + 6 + 1, false, 6), "stride sent");
    std::vector<std::vector<uint8_t> > one(1, stream.bytes);
    stream.bytes.clear();
    std::vector<uint16_t> spriteCanvas(6 * 4, 0);
    check(paint(one, spriteCanvas, 6) && spriteCanvas[7] == 0x2007 && spriteCanvas[9] == 0x2009 &&
              spriteCanvas[13] == 0x200D && spriteCanvas[15] == 0x200F && spriteCanvas[6] == 0 && spriteCanvas[10] == 0,
          "stride picks the rectangle out of the canvas");

    // Refused: no pixels, no size, a stride shorter than a row, past column 65535, no room for one pixel.
    uint32_t failedBefore = mirror.failedPackets();
    check(!mirror.sendColorRectangle(0, 0, 0, 1, 1, nullptr, false) &&
              !mirror.sendColorRectangle(0, 0, 0, 0, 1, wide, false) &&
              !mirror.sendColorRectangle(0, 0, 0, 1, 0, wide, false) &&
              !mirror.sendColorRectangle(0, 0, 0, 4, 1, wide, false, 3) &&
              !mirror.sendColorRectangle(0, 65535, 0, 2, 1, wide, false),
          "bad rectangles refused");
    check(stream.bytes.empty(), "nothing written for refused rectangles");
    check(mirror.failedPackets() == failedBefore + 5, "one failure per refused call");
    FakeUdp tinyUdp;
    mirror.begin(tinyUdp, IPAddress(192, 168, 1, 2), 5556, atc_mirror::kRectangleOverhead + 1);
    check(!mirror.sendColorRectangle(0, 0, 0, 1, 1, wide, false) && tinyUdp.datagrams.empty(), "no room for a pixel");
    check(mirror.failedPackets() == 1, "no room for a pixel is one failure");

    // A sink that refuses a packet part-way: false, one failure, the pieces before it sent.
    static int accepted = 0;
    accepted = 0;
    mirror.begin([](const uint8_t*, size_t) { return ++accepted < 2; },
                 static_cast<size_t>(atc_mirror::kRectangleOverhead + 2 * 30));
    check(!mirror.sendColorRectangle(0, 0, 0, 10, 9, area, false), "refused part-way");
    check(accepted == 2 && mirror.failedPackets() == 1, "stops at the first refused piece, one failure");
  }

  // GrayArea: the vector on a Stream, a frame in bands over UDP, a row in pieces, an area inside a canvas.
  {
    mirror.begin(stream);
    const uint8_t grey[4] = {0xF8, 0x10, 0x0A, 0x50};
    check(mirror.sendGrayArea(5, 1, 0, 3, 2, grey) && streamEquals(stream, vec("gray-area-3x2-at-1-0")), "grey vector");

    // A 256 x 64 frame over UDP: bands of 11 rows of 128 bytes (1440 bytes fit 1460), 6 datagrams.
    static uint8_t frame[128 * 64];
    for (size_t i = 0; i < sizeof(frame); ++i) frame[i] = static_cast<uint8_t>(i * 2654435761UL >> 13);
    FakeUdp greyUdp;
    mirror.begin(greyUdp, IPAddress(192, 168, 1, 2), 5556);
    check(mirror.sendGrayArea(0, 0, 0, 256, 64, frame), "grey frame sent");
    check(greyUdp.datagrams.size() == 6, "grey frame in 6 datagrams");
    Rect band, last;
    check(readGray(greyUdp.datagrams[1], band) && band.y == 11 && band.height == 11 && band.width == 256 &&
              readGray(greyUdp.datagrams[5], last) && last.y == 55 && last.height == 9,
          "grey bands of 11 rows, the last of 9");
    std::vector<uint8_t> greyCanvas(256 * 64, 0);
    bool same = paintGray(greyUdp.datagrams, greyCanvas, 256);
    for (size_t y = 0; same && y < 64; ++y) {
      for (size_t x = 0; same && x < 256; ++x) same = greyCanvas[y * 256 + x] == levelAt(frame, 128, x, y);
    }
    check(same, "grey bands rebuild the frame");

    // A row wider than a packet: 8 bytes (16 pixels) per 28-byte datagram, a 41 x 2 area at (2, 3) in 6 pieces that
    // each start on a whole byte of the row.
    FakeUdp narrowGrey;
    mirror.begin(narrowGrey, IPAddress(192, 168, 1, 2), 5556, atc_mirror::kRectangleOverhead + 8);
    uint8_t row41[21 * 2];
    for (size_t i = 0; i < sizeof(row41); ++i) row41[i] = static_cast<uint8_t>(0x11 * (i % 15) + 1);
    check(mirror.sendGrayArea(0, 2, 3, 41, 2, row41), "wide grey rows sent");
    Rect p0, p1, p2;
    check(narrowGrey.datagrams.size() == 6 && readGray(narrowGrey.datagrams[0], p0) &&
              readGray(narrowGrey.datagrams[1], p1) && readGray(narrowGrey.datagrams[2], p2) && p0.x == 2 &&
              p0.width == 16 && p1.x == 18 && p1.width == 16 && p2.x == 34 && p2.width == 9 && p0.height == 1,
          "a grey row in pieces of whole bytes");
    std::vector<uint8_t> wideGrey(50 * 10, 0);
    bool rebuilt = paintGray(narrowGrey.datagrams, wideGrey, 50);
    for (size_t y = 0; rebuilt && y < 2; ++y) {
      for (size_t x = 0; rebuilt && x < 41; ++x) rebuilt = wideGrey[(3 + y) * 50 + 2 + x] == levelAt(row41, 21, x, y);
    }
    check(rebuilt, "grey pieces rebuild the rows");

    // An area inside a larger 4-bit canvas (Adafruit_GrayOLED's buffer): stride = the canvas's bytes per row, the
    // pointer at the byte of the area's first pixel (an even column).
    mirror.begin(stream);
    uint8_t canvas4[4 * 3];
    for (size_t i = 0; i < sizeof(canvas4); ++i) canvas4[i] = static_cast<uint8_t>(0x10 * i + i);
    check(mirror.sendGrayArea(3, 2, 1, 4, 2, canvas4 + 4 + 1, 4), "grey stride sent");
    std::vector<std::vector<uint8_t> > greyOne(1, stream.bytes);
    stream.bytes.clear();
    std::vector<uint8_t> strideCanvas(8 * 3, 0);
    check(paintGray(greyOne, strideCanvas, 8) && strideCanvas[8 + 2] == 5 && strideCanvas[8 + 5] == 6 &&
              strideCanvas[16 + 2] == 9 && strideCanvas[16 + 5] == 0x0A && strideCanvas[8 + 1] == 0,
          "grey stride picks the area out of the canvas");

    // Refused: no levels, no size, a stride shorter than a row, past column 65535, no room for two pixels.
    uint32_t failedBefore = mirror.failedPackets();
    check(!mirror.sendGrayArea(0, 0, 0, 1, 1, nullptr) && !mirror.sendGrayArea(0, 0, 0, 0, 1, grey) &&
              !mirror.sendGrayArea(0, 0, 0, 1, 0, grey) && !mirror.sendGrayArea(0, 0, 0, 5, 1, grey, 2) &&
              !mirror.sendGrayArea(0, 65535, 0, 2, 1, grey),
          "bad grey areas refused");
    check(stream.bytes.empty() && mirror.failedPackets() == failedBefore + 5, "one failure per refused grey area");
    FakeUdp tinyGrey;
    mirror.begin(tinyGrey, IPAddress(192, 168, 1, 2), 5556, atc_mirror::kRectangleOverhead);
    check(!mirror.sendGrayArea(0, 0, 0, 2, 1, grey) && tinyGrey.datagrams.empty(), "no room for two grey pixels");
  }

  // The tee: I2C, D/C SPI, ST7920 serial and MAX7219 latch buses.
  mirror.begin(collect);
  u8x8_t oled = {};
  oled.byte_cb = u8x8_byte_arduino_hw_i2c;
  oled.cad_cb = u8x8_cad_001;
  oled.display_cb = u8x8_d_ssd1306;
  oled.i2c_address = 255;
  check(atcMirrorTee(&oled, mirror, 0), "tee installed");
  check(oled.byte_cb == atcMirrorTeeByteCb, "byte_cb replaced");
  check(atcMirrorTee(&oled, mirror, 0), "tee installed twice");
  oled.i2c_address = 0x78;  // set by CAD INIT
  start(&oled); sendByte(&oled, 0x00); sendByte(&oled, 0x8D); sendByte(&oled, 0x14); stop(&oled);
  const uint8_t i2cExpected[4] = {0x3C, 0x00, 0x8D, 0x14};
  check(packets.size() == 1 && samePacket(packets[0], 0, 0x22, i2cExpected, 4), "I2C transaction -> I2cWrite 3C 00 8D 14");
  check(busLog.size() == 1 + 3 * 2 + 1 && busLog[1] == U8X8_MSG_BYTE_SEND && busLog[2] == 1000, "inner got every call");
  packets.clear();

  u8x8_t spi = {};
  spi.byte_cb = u8x8_byte_arduino_hw_spi;
  spi.cad_cb = u8x8_cad_001;
  spi.display_cb = u8x8_d_ssd1306;
  check(atcMirrorTee(&spi, mirror, 1), "spi tee");
  start(&spi);
  setDc(&spi, 0); sendByte(&spi, 0xAE); setDc(&spi, 0); sendByte(&spi, 0xD5); setDc(&spi, 0); sendByte(&spi, 0x80);
  const uint8_t d[4] = {0x00, 0xFF, 0x01, 0x7F};
  setDc(&spi, 1); sendBytes(&spi, 4, d);
  stop(&spi);
  const uint8_t cmds[3] = {0xAE, 0xD5, 0x80};
  check(packets.size() == 2 && samePacket(packets[0], 1, 0x20, cmds, 3) && samePacket(packets[1], 1, 0x21, d, 4),
        "SPI: Commands AE D5 80 then Data");
  packets.clear();

  u8x8_t lcd = {};
  lcd.byte_cb = u8x8_byte_arduino_hw_spi;
  lcd.cad_cb = u8x8_cad_st7920_spi;
  check(atcMirrorTee(&lcd, mirror, 2), "st7920 tee");
  start(&lcd); sendByte(&lcd, 0xF8); sendByte(&lcd, 0x30); sendByte(&lcd, 0x00); stop(&lcd);
  const uint8_t st[3] = {0xF8, 0x30, 0x00};
  check(packets.size() == 1 && samePacket(packets[0], 2, 0x21, st, 3), "ST7920 -> Data F8 30 00");
  packets.clear();

  u8x8_t mx = {};
  mx.byte_cb = u8x8_byte_arduino_hw_spi;
  mx.display_cb = u8x8_d_max7219_32x8;
  check(atcMirrorTee(&mx, mirror, 3), "max tee");
  start(&mx);
  for (int i = 0; i < 4; ++i) { sendByte(&mx, 0x0C); sendByte(&mx, 0x01); }
  stop(&mx);
  const uint8_t lx[8] = {0x0C, 0x01, 0x0C, 0x01, 0x0C, 0x01, 0x0C, 0x01};
  check(packets.size() == 1 && samePacket(packets[0], 3, 0x24, lx, 8), "MAX7219 -> Latch");
  packets.clear();

  u8x8_t extra = {};
  extra.byte_cb = u8x8_byte_arduino_hw_spi;
  check(!atcMirrorTee(&extra, mirror, 5), "fifth display refused");
  atcMirrorUntee(&mx);
  check(mx.byte_cb == u8x8_byte_arduino_hw_spi, "untee restores");
  check(atcMirrorTee(&extra, mirror, 5), "slot freed by untee");

  // Checked (bool) callbacks, the default heap limit and a re-tee that flushes pending bytes.
  {
    AtcDisplayMirror m;
    static int calls = 0;
    m.begin([](const uint8_t*, size_t) { ++calls; return false; });
    check(!m.sendReset(0) && calls == 1, "bool lambda returning false -> send false");
    m.begin([](const uint8_t*, size_t) { ++calls; return true; });
    check(m.sendReset(0) && calls == 2, "bool lambda returning true -> send true");
    m.begin(checkedFn);
    check(!m.sendReset(0), "bool function pointer");
    m.begin(AtcDisplayMirror::CheckedPacketCallback(checkedFn));
    check(!m.sendReset(0), "explicit CheckedPacketCallback");
    m.begin([](const uint8_t*, size_t) { ++calls; });
    check(m.sendReset(0) && calls == 3, "void lambda still works");
    uint8_t buf[16];
    m.begin([](const uint8_t*, size_t) { return false; }, buf, sizeof(buf));
    check(!m.sendReset(0), "bool lambda with caller buffer");
    FakeStream fs;
    m.begin(fs);
    check(m.sendReset(0) && fs.bytes.size() == 12, "Stream overload still chosen");
    static uint8_t big[65536];
    m.begin(collect);
    check(m.sendData(0, big, 65536), "default heap limit fits a 65,536-byte Data payload");
    check(AtcDisplayMirror::kDefaultCallbackHeapLimit == 65548, "default heap limit 65,548");
    packets.clear();

    mirror.begin(collect);
    u8x8_t re = {};
    re.byte_cb = u8x8_byte_arduino_hw_spi;
    atcMirrorUntee(&extra);
    check(atcMirrorTee(&re, mirror, 6), "re tee first");
    start(&re); setDc(&re, 0); sendByte(&re, 0xAE);
    check(packets.empty(), "pending bytes not sent yet");
    check(atcMirrorTee(&re, mirror, 7), "re tee second");
    const uint8_t ae[1] = {0xAE};
    check(packets.size() == 1 && samePacket(packets[0], 6, 0x20, ae, 1), "re-tee flushes pending to old id");
    packets.clear();
  }

  std::printf("%s: %d failures\n", failures == 0 ? "OK" : "FAILED", failures);
  return failures == 0 ? 0 : 1;
}
