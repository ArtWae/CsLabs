using System;
using System.IO;
using NUnit.Framework;
using directory_tree;

public class TreeBuilderTests {
    [Test]
    public void BuildTree_PreservesNesting() {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "tree.txt");
        DirectoryNode tree = TreeBuilder.Build(File.ReadAllLines(path));

        Assert.That(tree.Children[0].Children[0].Name, Is.EqualTo("C"));
    }

    [Test]
    public void Render_PreservesSiblingsAfterBlankLinesAndEnd() {
        DirectoryNode tree = TreeBuilder.Build(new string[] {
            "A", "", "BEGIN B", "BEGIN C", "END", "", "BEGIN D", "END", "END", "", "BEGIN E", "BEGIN F", "END", "END"
        });

        string[] lines = TreeBuilder.Render(tree, true)
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.That(lines, Is.EqualTo(new string[] { "A (2)", "├─B (2)", "│ ├─C (0)",
            "│ └─D (0)", "└─E (1)", "  └─F (0)" }));
    }

    [TestCase("A", "BEGIN B")]
    [TestCase("A", "END")]
    [TestCase("A", "BEGIN ")]
    public void BuildTree_RejectsInvalidDescription(string root, string line) {
        Assert.Throws<FormatException>(() => TreeBuilder.Build(new string[] { root, line }));
    }
}
