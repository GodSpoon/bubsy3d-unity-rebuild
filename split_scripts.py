#!/usr/bin/env python3
"""Split monolithic decompiled .cs files into individual class files for Unity."""
import re
import os
from pathlib import Path

def parse_classes(content, source_file):
    """Parse a decompiled.cs file and yield (namespace, class_name, full_content)."""
    lines = content.split('\n')

    # Track state
    in_namespace = False
    namespace_stack = []
    namespace_start_line = 0
    class_depth = 0
    in_class = False
    class_start = 0
    class_name = None
    current_indent = ""

    i = 0
    while i < len(lines):
        line = lines[i]

        # Detect namespace
        ns_match = re.match(r'^(\s*)namespace\s+(\S+)', line)
        if ns_match and class_depth == 0:
            indent = ns_match.group(1)
            ns_name = ns_match.group(2)
            namespace_stack.append((ns_name, i, indent))
            # Skip the namespace opening brace detection for simplicity
            # Just track the namespace name
            i += 1
            continue

        # Detect class/struct/interface/enum
        class_match = re.match(r'^(\s*)(public|private|internal|protected)?\s*(static\s+)?(class|struct|interface|enum)\s+(\w+)', line)
        if class_match:
            indent = class_match.group(1)
            class_name = class_match.group(5)
            class_start = i
            class_depth = 1
            brace_count = line.count('{') - line.count('}')
            in_class = True

            # Find matching closing brace
            j = i + 1
            while j < len(lines) and class_depth > 0:
                brace_count += lines[j].count('{') - lines[j].count('}')
                if brace_count == 0:
                    break
                j += 1

            class_end = j
            class_lines = lines[class_start:class_end+1]
            class_content = '\n'.join(class_lines)

            # Determine namespace
            ns = None
            for ns_name, ns_line, ns_indent in reversed(namespace_stack):
                if ns_indent == '' or class_start > ns_line:
                    ns = ns_name
                    break

            yield (ns, class_name, class_content)
            i = j + 1
            in_class = False
            class_name = None
            continue

        # Detect namespace closing
        if class_depth == 0 and re.match(r'^\s*\}', line) and namespace_stack:
            namespace_stack.pop()

        i += 1

def split_file(input_path, output_dir):
    """Split a decompiled.cs file into individual class files."""
    with open(input_path, 'r', encoding='utf-8', errors='replace') as f:
        content = f.read()

    os.makedirs(output_dir, exist_ok=True)
    source_name = Path(input_path).stem  # e.g. "Assembly-CSharp-firstpass.decompiled"

    count = 0
    for ns, class_name, class_content in parse_classes(content, input_path):
        if ns:
            # Create namespace directory
            ns_dir = os.path.join(output_dir, ns.replace('.', os.sep))
            os.makedirs(ns_dir, exist_ok=True)
            file_path = os.path.join(ns_dir, f"{class_name}.cs")
        else:
            file_path = os.path.join(output_dir, f"{class_name}.cs")

        # Handle duplicates
        if os.path.exists(file_path):
            file_path = os.path.join(os.path.dirname(file_path), f"{source_name}_{class_name}.cs")

        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(class_content)
            f.write('\n')

        count += 1

    print(f"  Split {count} classes from {input_path.name} -> {output_dir}")
    return count

def main():
    base = Path("/Users/sking/SPOON_GIT/bubsy3d-unity/Assets/Scripts")
    decomp_dir = Path("/Users/sking/SPOON_GIT/bubsy3d/decompiled")

    total = 0
    for asm_dir in decomp_dir.iterdir():
        if not asm_dir.is_dir():
            continue
        cs_file = list(asm_dir.glob("*.decompiled.cs"))
        if not cs_file:
            continue

        asm_name = asm_dir.name  # e.g. "Assembly-CSharp-firstpass"
        output_dir = base / asm_name

        print(f"Processing {asm_name}...")
        count = split_file(cs_file[0], str(output_dir))
        total += count

    print(f"\nTotal: {total} class files created")

if __name__ == "__main__":
    main()
