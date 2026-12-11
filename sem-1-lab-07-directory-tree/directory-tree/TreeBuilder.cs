using System;
using System.Collections.Generic;
using System.Text;

namespace directory_tree;

public class TreeBuilder {
    private string[] lines;
    private int lineIndex = 1;

    private TreeBuilder(string[] lines) {
        this.lines = lines;
    }

    public static DirectoryNode Build(string[] lines) {
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0])) {
            throw new FormatException("В первой строке должно быть имя корневого каталога.");
        }

        TreeBuilder builder = new TreeBuilder(lines);
        return builder.readDirectory(lines[0].Trim(), true);
    }

    private DirectoryNode readDirectory(string name, bool isRoot) {
        List<DirectoryNode> children = new List<DirectoryNode>();
        while (lineIndex < lines.Length) {
            string line = lines[lineIndex].Trim();
            lineIndex++;
            if (line.Length == 0) {
                continue;
            }

            if (line == "END") {
                if (isRoot) {
                    throw new FormatException("Строка " + lineIndex + ": лишний END.");
                }

                return new DirectoryNode(name, children);
            }

            if (!line.StartsWith("BEGIN ", StringComparison.Ordinal)) {
                throw new FormatException("Строка " + lineIndex + ": ожидается BEGIN с именем каталога или END.");
            }

            string childName = line.Substring("BEGIN ".Length).Trim();
            children.Add(readDirectory(childName, false));
        }

        if (!isRoot) {
            throw new FormatException("Каталог «" + name + "» не закрыт через END.");
        }

        return new DirectoryNode(name, children);
    }

    public static string Render(DirectoryNode root) {
        return Render(root, false);
    }

    public static string Render(DirectoryNode root, bool showCounts) {
        StringBuilder result = new StringBuilder();
        appendNode(result, root, "", "", showCounts);
        return result.ToString();
    }

    private static void appendNode(StringBuilder result, DirectoryNode node, string prefix, string indent, bool showCounts) {
        List<DirectoryNode> children = node.Children;
        result.Append(prefix).Append(node.Name);
        if (showCounts) {
            result.Append(" (").Append(children.Count).Append(')');
        }

        result.AppendLine();
        for (int i = 0; i < children.Count; i++) {
            if (i == children.Count - 1) {
                appendNode(result, children[i], indent + "└─", indent + "  ", showCounts);
            } else {
                appendNode(result, children[i], indent + "├─", indent + "│ ", showCounts);
            }
        }
    }
}
