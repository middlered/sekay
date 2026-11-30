"""Carry forward basic-block labels when updating a snapshot."""

import re
import collections
import difflib


def previous_methods(text):
    methods = {}
    if text:
        for chunk in text.split("    // Method: ")[1:]:
            name, signature, *lines = chunk.splitlines()
            blocks = []
            for line in lines:
                header = re.fullmatch(r"    (B\d+): // (\d+) bytes", line)
                if header:
                    blocks.append((header[1], int(header[2]), []))
                elif line.startswith("        "):
                    blocks[-1][2].append(line.strip())
            methods[name, signature.strip()] = blocks
    return methods


def fingerprint(block):
    return block[1], tuple(
        re.sub(r"goto B\d+;", "goto BLOCK;", line) for line in block[2]
    )


def stabilize(old, new):
    if not old:
        return new
    old_keys, new_keys = [list(map(fingerprint, blocks)) for blocks in (old, new)]
    # Match contiguous runs, including unchanged runs on either side of an insertion.
    matcher = difflib.SequenceMatcher(None, old_keys, new_keys, autojunk=False)
    mapping = {}
    for i, j, length in matcher.get_matching_blocks():
        for k in range(length):
            mapping[new[j + k][0]] = old[i + k][0]
    # A moved block can still be identified by a fingerprint unique in both versions.
    positions = {key: i for i, key in enumerate(old_keys)}
    counts_old, counts_new = map(collections.Counter, (old_keys, new_keys))
    for j, key in enumerate(new_keys):
        if counts_old[key] == counts_new[key] == 1:
            mapping[new[j][0]] = old[positions[key]][0]
    next_id = 1 + max(int(label[1:]) for label, _, _ in old)
    for label, _, _ in new:
        if label not in mapping:
            mapping[label] = f"B{next_id}"
            next_id += 1
    assert len(set(mapping.values())) == len(new)
    return [
        (
            mapping[label],
            size,
            [
                re.sub(r"(?<=goto )B\d+(?=;)", lambda m: mapping[m[0]], line)
                for line in lines
            ],
        )
        for label, size, lines in new
    ]
