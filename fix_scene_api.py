#!/usr/bin/env python3
"""Fix deprecated Application.LoadLevel -> SceneManager.LoadScene across all scripts."""
import os
import re
from pathlib import Path

scripts_dir = Path("/Users/sking/SPOON_GIT/bubsy3d-unity/Assets/Scripts")

for cs_file in scripts_dir.rglob("*.cs"):
    content = cs_file.read_text(encoding='utf-8', errors='replace')
    original = content

    # Skip if already using SceneManager
    if 'SceneManager.LoadScene' in content:
        continue

    # Add using if needed and not present
    if 'using UnityEngine.SceneManagement;' not in content:
        # Add after last using
        lines = content.split('\n')
        insert_idx = 0
        for i, line in enumerate(lines):
            if line.startswith('using '):
                insert_idx = i + 1
        # Insert the using statement
        if insert_idx > 0:
            lines.insert(insert_idx, 'using UnityEngine.SceneManagement;')
            content = '\n'.join(lines)

    # Replace Application.LoadLevel with SceneManager.LoadScene
    content = re.sub(r'Application\.LoadLevelAsync\(', 'SceneManager.LoadSceneAsync(', content)
    content = re.sub(r'Application\.LoadLevel\(', 'SceneManager.LoadScene(', content)

    if content != original:
        cs_file.write_text(content, encoding='utf-8')
        print(f"Fixed: {cs_file.relative_to(scripts_dir)}")
    else:
        print(f"OK: {cs_file.relative_to(scripts_dir)}")
