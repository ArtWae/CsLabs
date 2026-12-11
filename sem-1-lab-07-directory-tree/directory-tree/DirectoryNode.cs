using System.Collections.Generic;

namespace directory_tree;

public class DirectoryNode {
    private string name;
    private List<DirectoryNode> children;

    public DirectoryNode(string name, List<DirectoryNode> children) {
        this.name = name;
        this.children = new List<DirectoryNode>(children);
    }

    public string Name {
        get {
            return name;
        }
    }

    public List<DirectoryNode> Children {
        get {
            return new List<DirectoryNode>(children);
        }
    }
}
