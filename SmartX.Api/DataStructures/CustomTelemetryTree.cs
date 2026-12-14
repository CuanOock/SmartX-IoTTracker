using System;
using System.Collections.Generic;
using SmartX.Api.Models;

namespace SmartX.Api.DataStructures;

public class TreeNode
{
    public DateTime Key { get; set; }
    public TelemetryRecord Value { get; set; }
    public TreeNode? Left { get; set; }
    public TreeNode? Right { get; set; }

    public TreeNode(DateTime key, TelemetryRecord value)
    {
        Key = key;
        Value = value;
    }
}

public class CustomTelemetryTree
{
    private TreeNode? _root;

    public void Insert(TelemetryRecord record)
    {
        _root = InsertRec(_root, record.Timestamp, record);
    }

    private TreeNode InsertRec(TreeNode? root, DateTime key, TelemetryRecord value)
    {
        if (root == null)
        {
            root = new TreeNode(key, value);
            return root;
        }

        if (key < root.Key)
            root.Left = InsertRec(root.Left, key, value);
        else if (key > root.Key)
            root.Right = InsertRec(root.Right, key, value);

        return root;
    }

    public List<TelemetryRecord> GetRange(DateTime start, DateTime end)
    {
        var results = new List<TelemetryRecord>();
        GetRangeRec(_root, start, end, results);
        return results;
    }

    private void GetRangeRec(TreeNode? node, DateTime start, DateTime end, List<TelemetryRecord> results)
    {
        if (node == null) return;

        if (start <= node.Key && node.Key <= end)
        {
            results.Add(node.Value);
            GetRangeRec(node.Left, start, end, results);
            GetRangeRec(node.Right, start, end, results);
        }
        else if (node.Key < start)
        {
            GetRangeRec(node.Right, start, end, results);
        }
        else if (node.Key > end)
        {
            GetRangeRec(node.Left, start, end, results);
        }
    }
}