import argparse
import struct
import zipfile
from pathlib import Path

def update_pe_version(data):
    data = bytearray(data)
    pe = struct.unpack_from("<I", data, 0x3C)[0]
    assert data[pe : pe + 4] == b"PE\0\0"
    count = struct.unpack_from("<H", data, pe + 6)[0]
    optional_size = struct.unpack_from("<H", data, pe + 20)[0]
    sections = pe + 24 + optional_size
    resources = []
    for index in range(count):
        offset = sections + index * 40
        if data[offset : offset + 8].rstrip(b"\0") == b".rsrc":
            size, start = struct.unpack_from("<II", data, offset + 16)
            resources.append((start, start + size))
    assert len(resources) == 1
    start, end = resources[0]
    block = data[start:end]
    magic = struct.pack("<I", 0xFEEF04BD)
    assert block.count(magic) == 1
    fixed = start + block.index(magic)
    assert struct.unpack_from("<II", data, fixed + 8) == (2 << 16 | 40, 15 << 16 | 1)
    struct.pack_into("<IIII", data, fixed + 8, 2 << 16 | 40, 16 << 16 | 1, 2 << 16 | 40, 16 << 16 | 1)
    old = "2.40.15.1".encode("utf-16-le")
    new = "2.40.16.1".encode("utf-16-le")
    block = data[start:end]
    assert block.count(old) >= 2, "Expected FileVersion and ProductVersion strings"
    data[start:end] = block.replace(old, new)
    assert old not in data[start:end]
    return bytes(data)

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--source-zip", required=True)
    parser.add_argument("--patched-dll", required=True)
    parser.add_argument("--output", required=True)
    args = parser.parse_args()
    path = Path(args.patched_dll)
    data = update_pe_version(path.read_bytes())
    path.write_bytes(data)
    with zipfile.ZipFile(args.source_zip) as source, zipfile.ZipFile(args.output, "w", zipfile.ZIP_DEFLATED) as output:
        assert source.testzip() is None
        names = set()
        for entry in source.infolist():
            name = entry.filename.replace("\\", "/")
            if "/mods/" in name or name.endswith("/mods"):
                continue
            assert name.startswith("BepInEx/") and ".." not in Path(name).parts
            if name in names:
                continue
            names.add(name)
            payload = source.read(entry)
            if name.endswith("/lynesth.bd2.browndustx.dll"):
                payload = data
            if name.endswith("/version.txt"):
                payload = b"2.40.16.1\n"
            output.writestr(name, payload)
        resources = "BepInEx/plugins/BrownDustX/resources/"
        if resources not in names:
            output.writestr(resources, b"")
    print("PACKAGED", args.output)

if __name__ == "__main__":
    main()
