using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgorithmsAndDataStructures.Tests;

[TestClass]
public class GraphAlgorithmsTests
{
  private static Dictionary<string, List<string>> Graph() => new()
  {
    ["A"] = ["B", "C"],
    ["B"] = ["D", "C"],
    ["C"] = ["D"],
    ["D"] = ["A"],
    ["Z"] = []
  };

  private static string[] Capture(Action action)
  {
    TextWriter original = Console.Out;
    using StringWriter writer = new();
    try
    {
      Console.SetOut(writer);
      action();
    }
    finally
    {
      Console.SetOut(original);
    }
    return writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
  }

  [TestMethod]
  public void BfsVisitsCycleAndCrossEdgesOnceInQueueOrder()
  {
    CollectionAssert.AreEqual(new[] { "A", "B", "C", "D" }, Capture(() => GraphAlgorithms.BFS(Graph(), "A")));
  }

  [TestMethod]
  public void DfsVisitsCycleAndCrossEdgesOnceInStackOrder()
  {
    CollectionAssert.AreEqual(new[] { "A", "B", "D", "C" }, Capture(() => GraphAlgorithms.DFS(Graph(), "A")));
  }

  [TestMethod]
  public void IsolatedAndMissingStartVisitsOnlyStart()
  {
    foreach (Action<Dictionary<string, List<string>>, string> traverse in
        new Action<Dictionary<string, List<string>>, string>[] { GraphAlgorithms.BFS, GraphAlgorithms.DFS })
    {
      CollectionAssert.AreEqual(new[] { "Z" }, Capture(() => traverse(Graph(), "Z")));
      CollectionAssert.AreEqual(new[] { "X" }, Capture(() => traverse(Graph(), "X")));
    }
  }
}
