using System;
using System.IO;

namespace directory_tree;

public static class Program {
    private static void Main(string[] args) {
        bool showCounts = false;
        foreach (string arg in args) {
            if (arg == "--counts") {
                showCounts = true;
            } else {
                Console.Error.WriteLine("Использование: directory-tree [--counts]");
                return;
            }
        }

        string path = Path.Combine(AppContext.BaseDirectory, "tree.txt");
        try {
            string[] lines = File.ReadAllLines(path);
            DirectoryNode root = TreeBuilder.Build(lines);
            Console.Write(TreeBuilder.Render(root, showCounts));
        } catch (Exception error) {
            Console.Error.WriteLine(error.Message);
        }
    }
}
