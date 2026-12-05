public static class GraphAlgorithms
{
  public static void BFS(Dictionary<string, List<string>> graph, string start)
  {
    Queue<string> queue = new();
    HashSet<string> visited = [];

    queue.Enqueue(start);
    visited.Add(start);

    while (queue.Count > 0)
    {
      string current = queue.Dequeue();
      Console.WriteLine(current);
      bool hasNeighbors = graph.TryGetValue(current, out List<string>? neighbors);

      if (hasNeighbors && neighbors is not null)
      {
        foreach (var neighbor in neighbors)
        {
          if (!visited.Contains(neighbor))
          {
            queue.Enqueue(neighbor);
            visited.Add(neighbor);
          }
        }
      }
    }
  }
  public static void DFS(Dictionary<string, List<string>> graph, string start)
  {
    Stack<string> stack = new();
    HashSet<string> visited = [];

    stack.Push(start);

    while (stack.Count > 0)
    {
      string current = stack.Pop();
      if (visited.Contains(current))
      {
        continue;
      }
      visited.Add(current);
      Console.WriteLine(current);
      bool hasNeighbors = graph.TryGetValue(current, out List<string>? neighbors);

      if (hasNeighbors && neighbors is not null)
      {
        for (int i = neighbors.Count - 1; i >= 0; i--)
        {
          string neighbor = neighbors[i];

          if (!visited.Contains(neighbor))
          {
            stack.Push(neighbor);
          }
        }
      }
    }
  }
}
