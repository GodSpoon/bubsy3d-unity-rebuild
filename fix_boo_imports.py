#!/usr/bin/env python3
"""Fix missing using statements in split UnityScript files."""
import os
import re
from pathlib import Path

# Files in Assembly-UnityScript-firstpass that need Boo.Lang.Runtime
# We detected this by finding RuntimeServices usage in the original decompiled file

# Find all files that reference Boo types
boo_types = ['RuntimeServices', 'Boo.Lang', 'RuntimeAttribute', 'BooAttribute',
             'MetaClass', 'Stopwatch', 'Hash', 'List', 'Builtins', 'Runtime']

scripts_dir = Path("/Users/sking/SPOON_GIT/bubsy3d-unity/Assets/Scripts/Assembly-UnityScript-firstpass")

for f in scripts_dir.glob("*.cs"):
    content = f.read_text(encoding='utf-8', errors='replace')
    needs_boo = any(t in content for t in boo_types)

    if needs_boo and not content.startswith("using Boo.Lang"):
        # Add using statements at the top
        if not content.startswith("using System"):
            new_content = "using System;\nusing System.Collections;\nusing System.Collections.Generic;\nusing Boo.Lang;\nusing Boo.Lang.Runtime;\n\n" + content
        else:
            # Find where to insert Boo.Lang (after last using)
            lines = content.split('\n')
            insert_idx = 0
            for i, line in enumerate(lines):
                if line.startswith("using "):
                    insert_idx = i + 1
            if insert_idx > 0 and "using Boo.Lang" not in content[:200]:
                lines.insert(insert_idx, "using Boo.Lang;\nusing Boo.Lang.Runtime;")
                new_content = '\n'.join(lines)

        if new_content != content:
            f.write_text(new_content, encoding='utf-8')
            print(f"Fixed: {f.name}")
        else:
            print(f"Skipped (no change): {f.name}")
    else:
        print(f"OK: {f.name}")
