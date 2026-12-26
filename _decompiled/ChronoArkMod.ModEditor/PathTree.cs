using System.Collections.Generic;

namespace ChronoArkMod.ModEditor;

public class PathTree
{
	public Dictionary<string, PathTree> child = new Dictionary<string, PathTree>();

	public PathTree Parent;

	public string PathString;

	public void Add(List<string> children)
	{
		if (children.Count != 0)
		{
			string text = children[0];
			children.RemoveAt(0);
			if (!child.ContainsKey(text))
			{
				child[text] = new PathTree();
				child[text].Parent = this;
				child[text].PathString = text;
			}
			child[text].Add(children);
		}
	}

	public override string ToString()
	{
		List<PathTree> list = new List<PathTree>();
		PathTree pathTree = this;
		string text = PathString;
		while (pathTree.Parent != null)
		{
			if (list.Contains(pathTree.Parent))
			{
				return "!!!!Recursive!!!!";
			}
			list.Add(pathTree.Parent);
			pathTree = pathTree.Parent;
			if (pathTree.Parent != null)
			{
				text = pathTree.PathString + "/" + text;
			}
		}
		return text;
	}
}
