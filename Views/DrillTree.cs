using System.Windows.Controls;
using SmartPOSv1.Models;

namespace SmartPOSv1.Views;

/// <summary>
/// A node of a category tree: the fields the tree goes down by (Category Tree Manager's Selected Order) and the values picked
/// so far. No value is All. The Default tree is All > Category > ufBrand > ufType (live original, live_parity/D2-002).
/// </summary>
public sealed class DrillNode(IReadOnlyList<string> order, IReadOnlyList<string> path)
{
    public IReadOnlyList<string> Path => path;

    /// <summary>The last field: nothing is below it.</summary>
    public bool IsLeaf => path.Count >= order.Count;

    private string NextField => order[Math.Min(path.Count, order.Count - 1)];

    /// <summary>Column header of the level below; the last level keeps its own. Brand and Type are user fields in the original.</summary>
    public string NextHeader => NextField is "Brand" or "Type" ? "uf" + NextField : NextField;

    public bool Holds(Product item) => !path.Where((value, level) => item.TreeField(order[level]) != value).Any();

    /// <summary>The group one level below this node that an item belongs to.</summary>
    public string GroupOf(Product item) => item.TreeField(NextField);

    /// <summary>The node of a group one level below.</summary>
    public DrillNode Child(string name) => new(order, [.. path, name]);
}

/// <summary>The category tree of Stock Transactions and the three drill down windows (Daily Sales, Stock, Sales Invoice Quantity).</summary>
public static class DrillTree
{
    /// <summary>Fills the tree with the groups of the items, level by level in <paramref name="order"/>, and picks All.</summary>
    public static void Fill(TreeView tree, IEnumerable<Product> items, IReadOnlyList<string> order)
    {
        tree.Items.Clear();
        var root = NewItem("All", new DrillNode(order, []), items.ToList());
        root.IsExpanded = true;
        tree.Items.Add(root);
        root.IsSelected = true;
    }

    private static TreeViewItem NewItem(string text, DrillNode node, IReadOnlyList<Product> items)
    {
        var item = new TreeViewItem { Header = text, Tag = node };
        if (!node.IsLeaf)
            foreach (var group in items.GroupBy(node.GroupOf).Where(g => g.Key.Length > 0).OrderBy(g => g.Key))
                item.Items.Add(NewItem(group.Key, node.Child(group.Key), group.ToList()));
        return item;
    }

    /// <summary>The picked node, or null when nothing is picked.</summary>
    public static DrillNode? Picked(TreeView tree) => (tree.SelectedItem as TreeViewItem)?.Tag as DrillNode;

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

    public static void SetExpanded(ItemsControl parent, bool expanded)
    {
        foreach (var item in parent.Items.OfType<TreeViewItem>())
        {
            item.IsExpanded = expanded;
            SetExpanded(item, expanded);
        }
    }
}
