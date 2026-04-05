#!/usr/bin/env python3
"""Fix missing 'using UnityEngine;' and other common issues in split scripts."""
import os
import re
from pathlib import Path

scripts_dir = Path("/Users/sking/SPOON_GIT/bubsy3d-unity/Assets/Scripts")

needed_using = "using UnityEngine;"
scene_using = "using UnityEngine.SceneManagement;"

# Files that need using UnityEngine (no Unity namespace found)
needs_unity_using = [
    # Assembly-CSharp files missing UnityEngine
    "AxKEaseHelper.cs",
    "FunFactTrigger.cs",
    "Escaper.cs",
    "CheatCoder.cs",
    "PlayerMove.cs",
    "CutsceneShot.cs",
    "SwayWindZone.cs",
    "ListEx.cs",
    "AxKEasing.cs",
    # Assembly-UnityScript-firstpass files missing UnityEngine
    "PostEffectsHelper.cs",
    "TimedObjectDestructor.cs",
    "AntialiasingAsPostEffect.cs",
    "ContrastEnhance.cs",
    "PostEffectsBase.cs",
]

for cs_file in scripts_dir.rglob("*.cs"):
    content = cs_file.read_text(encoding='utf-8', errors='replace')
    original = content

    # Skip if already has using UnityEngine
    if "using UnityEngine;" in content:
        pass
    else:
        # Add after last using or at start of file
        lines = content.split('\n')
        insert_idx = 0
        for i, line in enumerate(lines):
            if line.startswith('using '):
                insert_idx = i + 1
        lines.insert(insert_idx, "using UnityEngine;")
        content = '\n'.join(lines)

    if content != original:
        cs_file.write_text(content, encoding='utf-8')
        print(f"Fixed: {cs_file.relative_to(scripts_dir)}")
    else:
        print(f"OK: {cs_file.relative_to(scripts_dir)}")
