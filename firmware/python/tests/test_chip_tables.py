"""The chip byte of a Describe is listed in four places; they must agree."""
import pathlib
import re

from atc_display_mirror import Chip

REPO = pathlib.Path(__file__).resolve().parents[3]


def _pairs(path: pathlib.Path, pattern: str) -> dict:
    text = path.read_text(encoding="utf-8")
    return {name.lower(): int(value, 16) for name, value in re.findall(pattern, text, re.MULTILINE)}


def test_python_chips_match_csharp_arduino_and_the_protocol_doc():
    python = {member.name.lower(): member.value for member in Chip}
    csharp = _pairs(REPO / "src" / "Atc.Wpf.Displays" / "DisplayMirrorChip.cs", r"^\s*(\w+) = (?:0x)?([0-9A-Fa-f]+),")
    doc_text = (REPO / "docs" / "Displays" / "DisplayMirrorProtocol.md").read_text(encoding="utf-8")
    chips_section = doc_text.split("### Chips", 1)[1].split("\n## ", 1)[0]
    doc = {name.lower(): int(value, 16) for value, name in re.findall(r"\| `0x([0-9A-Fa-f]+)` \| (\w+) \|", chips_section)}

    # The Arduino header holds other enums too; compare only its Chip enum.
    header = (REPO / "firmware" / "arduino" / "AtcDisplayMirror" / "src" / "AtcMirrorProtocol.h").read_text(encoding="utf-8")
    chip_block = header.split("struct Chip {", 1)[1].split("};", 1)[0]
    arduino = {name.lower(): int(value, 16) for name, value in re.findall(r"(\w+) = 0x([0-9A-Fa-f]+)", chip_block)}

    assert csharp == python
    assert arduino == python
    assert doc == python