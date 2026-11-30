"""Compare overloads and normalized method bodies from two snapshots."""

from collections import defaultdict
from dataclasses import dataclass, field
from difflib import SequenceMatcher
from snapshot_reader import Snapshot


@dataclass
class Changes:
    added: list[tuple[str, str]] = field(default_factory=list)
    removed: list[tuple[str, str]] = field(default_factory=list)
    signatures: list[tuple[str, str, str]] = field(default_factory=list)
    bodies: list[tuple[int, int, str, str]] = field(default_factory=list)


def overload_groups(signatures):
    groups = defaultdict(list)
    for signature in sorted(signatures):
        head = signature.partition(" // ")[0].partition("(")[0].rstrip()
        if head.endswith(">"):
            depth = 0
            for index in range(len(head) - 1, -1, -1):
                depth += (head[index] == ">") - (head[index] == "<")
                if depth == 0:
                    head = head[:index]
                    break
        groups[head.split()[-1]].append(signature)
    return groups


def compare(old: Snapshot, new: Snapshot) -> Changes:
    changes = Changes()
    for path in sorted(old.types.keys() | new.types.keys()):
        before = old.types[path].methods if path in old.types else {}
        after = new.types[path].methods if path in new.types else {}
        shared = before.keys() & after.keys()
        pairs = [(sig, sig) for sig in shared]
        removed = overload_groups(before.keys() - shared)
        added = overload_groups(after.keys() - shared)
        for name in sorted(removed.keys() | added.keys()):
            left, right = removed[name], added[name]
            # A single remaining overload on each side is a signature-change candidate.
            if len(left) == len(right) == 1:
                changes.signatures.append((path, left[0], right[0]))
                pairs.append((left[0], right[0]))
            else:
                changes.added.extend((path, sig) for sig in right)
                changes.removed.extend((path, sig) for sig in left)
        for old_sig, new_sig in pairs:
            left, right = before[old_sig].body, after[new_sig].body
            if left == right:
                continue
            matches = SequenceMatcher(
                None, left, right, autojunk=False
            ).get_matching_blocks()
            total = len(left) + len(right)
            unmatched = total - 2 * sum(block.size for block in matches)
            if unmatched * 5 > total:
                changes.bodies.append((unmatched, total, path, new_sig))
    changes.bodies.sort(key=lambda row: (-row[0] / row[1], row[2], row[3]))
    return changes
