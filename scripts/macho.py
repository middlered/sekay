"""Read function boundaries from an ARM64 Mach-O image."""

import struct


def function_ranges(binary):
    if struct.unpack_from("<II", binary) != (0xFEEDFACF, 0x100000C):
        raise ValueError("Expected a thin arm64 Mach-O")
    position = 32
    for _ in range(struct.unpack_from("<I", binary, 16)[0]):
        command, size = struct.unpack_from("<II", binary, position)
        if (
            command == 0x19
            and binary[position + 8 : position + 24].rstrip(b"\0") == b"__TEXT"
        ):
            file_offset = struct.unpack_from("<Q", binary, position + 40)[0]
        if command == 0x26:
            start, length = struct.unpack_from("<II", binary, position + 8)
        position += size
    addresses = []
    address = value = shift = 0
    for byte in binary[start : start + length]:
        value |= (byte & 127) << shift
        if byte & 128:
            shift += 7
            continue
        if not value:
            break
        address += value
        addresses.append(address)
        value = shift = 0
    return file_offset, dict(zip(addresses, addresses[1:]))
