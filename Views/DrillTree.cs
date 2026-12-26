using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// A node of the Default category tree, All > Category > ufBrand > ufType (live original, live_parity/D2-002): depth 0 All,
/// 1 a category, 2 a brand, 3 a type.
/// </summary>
public sealed record DrillNode(int Depth, string Category, string Brand, string Type)
{
    public static readonly DrillNode All = new(0, "", "", "");
    private static readonly string[] LevelHeaders = ["Category", "ufBrand", "ufType"];

    /// <summary>A type: nothing is below it.</summary>
    public bool IsLeaf => Depth >= LevelHeaders.Length;

    /// <summary>Column header of the level below; a type keeps its own.</summary>
    public string NextHeader => LevelHeaders[Math.Min(Depth, LevelHeaders.Length - 1)];

    public bool Holds(string category, string brand, string type) =>
        (Depth < 1 || category == Category) && (Depth < 2 || brand == Brand) && (Depth < 3 || type == Type);

    public bool Holds(Product item) => Holds(item.Category, item.Brand, item.ItemType);

    /// <summary>The group one level below this node that an item belongs to.</summary>
    public string GroupOf(string category, string brand, string type) => Depth switch { 0 => category, 1 => brand, _ => type };

    public string GroupOf(Product item) => GroupOf(item.Category, item.Brand, item.ItemType);

    /// <summary>The node of a group one level below, or null under a type.</summary>
    public DrillNode? Child(string name) => Depth switch
    {
        0 => new(1, name, "", ""),
        1 => this with { Depth = 2, Brand = name },
        2 => this with { Depth = 3, Type = name },
        _ => null,
    };
}

/// <summary>The category tree of the three drill down windows (Daily Sales, Stock, Sales Invoice Quantity).</summary>
public static class DrillTree
{
    /// <summary>Fills the tree with the categories of the items, their brands and their types, and picks All.</summary>
    public static void Fill(TreeView tree, IEnumerable<Product> items)
    {
        tree.Items.Clear();
        var root = NewItem("All", DrillNode.All, items.ToList());
        root.IsExpanded = true;
        tree.Items.Add(root);
        root.IsSelected = true;
    }

    private static TreeViewItem NewItem(string text, DrillNode node, IReadOnlyList<Product> items)
    {
        var item = new TreeViewItem { Header = text, Tag = node };
        if (!node.IsLeaf)
            foreach (var group in items.GroupBy(node.GroupOf).Where(g => g.Key.Length > 0).OrderBy(g => g.Key))
                item.Items.Add(NewItem(group.Key, node.Child(group.Key)!, group.ToList()));
        return item;
    }

    public static DrillNode Picked(TreeView tree) => (tree.SelectedItem as TreeViewItem)?.Tag as DrillNode ?? DrillNode.All;

    /// <summary>Picks the group below the picked node and opens the tree down to it.</summary>
    public static void Open(TreeView tree, string name)
    {
        var parent = tree.SelectedItem as TreeViewItem ?? (TreeViewItem)tree.Items[0];
        if (parent.Items.OfType<TreeViewItem>().FirstOrDefault(i => (string)i.Header == name) is not { } item) return;
        for (var up = parent; up is not null; up = up.Parent as TreeViewItem) up.IsExpanded = true;
        item.IsSelected = true;
    }

    /// <summary>Picks the node above the picked one; false on All.</summary>
    public static bool Up(TreeView tree)
    {
        if (tree.SelectedItem is not TreeViewItem { Parent: TreeViewItem parent }) return false;
        parent.IsSelected = true;
        return true;
    }
}
