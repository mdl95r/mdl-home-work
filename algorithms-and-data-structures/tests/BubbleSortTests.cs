using AlgorithmsAndDataStructures.Algorithms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgorithmsAndDataStructures.Tests;

[TestClass]
public class BubbleSortTests
{
  [TestMethod]
  public void SortsDescendingInPlaceAndCountsOperations()
  {
    int[] numbers = [3, 1, 2];
    var (result, comparisons, swaps) = BubbleSorter.Sort(numbers);
    Assert.AreSame(numbers, result);
    CollectionAssert.AreEqual(new[] { 3, 2, 1 }, result);
    Assert.AreEqual(3, comparisons);
    Assert.AreEqual(1, swaps);
  }

  [TestMethod]
  public void AlreadyDescendingStopsAfterFirstPass()
  {
    var (result, comparisons, swaps) = BubbleSorter.Sort([4, 3, 2, 1]);
    CollectionAssert.AreEqual(new[] { 4, 3, 2, 1 }, result);
    Assert.AreEqual(3, comparisons);
    Assert.AreEqual(0, swaps);
  }

  [TestMethod]
  public void HandlesDuplicatesAndNegatives()
  {
    var (result, _, _) = BubbleSorter.Sort([3, -2, 3, 0, -2]);
    CollectionAssert.AreEqual(new[] { 3, 3, 0, -2, -2 }, result);
  }

  [TestMethod]
  public void EmptyAndSingleArraysHaveZeroOperations()
  {
    foreach (int[] input in new[] { Array.Empty<int>(), new[] { 42 } })
    {
      var (result, comparisons, swaps) = BubbleSorter.Sort(input);
      Assert.AreSame(input, result);
      Assert.AreEqual(0, comparisons);
      Assert.AreEqual(0, swaps);
    }
  }
}
