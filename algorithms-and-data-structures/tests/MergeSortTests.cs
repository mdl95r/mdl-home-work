using AlgorithmsAndDataStructures.Algorithms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgorithmsAndDataStructures.Tests;

[TestClass]
public class MergeSortTests
{
  [TestMethod]
  public void SplitEvenLengthIntoTwoEqualParts()
  {
    int[] numbers = { 9, 2, 4, 1 };
    (int[] left, int[] right) = MergeSorter.Split(numbers);

    CollectionAssert.AreEqual(new[] { 9, 2 }, left);
    CollectionAssert.AreEqual(new[] { 4, 1 }, right);
  }

  [TestMethod]
  public void SplitOddLengthKeepsOrder()
  {
    int[] numbers = { 8, 3, 6, 1, 5 };
    (int[] left, int[] right) = MergeSorter.Split(numbers);

    CollectionAssert.AreEqual(new[] { 8, 3 }, left);
    CollectionAssert.AreEqual(new[] { 6, 1, 5 }, right);
  }

  [TestMethod]
  public void SplitEmptyArray()
  {
    (int[] left, int[] right) = MergeSorter.Split(Array.Empty<int>());

    Assert.AreEqual(0, left.Length);
    Assert.AreEqual(0, right.Length);
  }

  [TestMethod]
  public void SplitReturnsIndependentArrays()
  {
    int[] numbers = { 8, 3, 6, 1 };
    (int[] left, int[] right) = MergeSorter.Split(numbers);
    left[0] = 999;

    CollectionAssert.AreEqual(new[] { 8, 3, 6, 1 }, numbers);
    CollectionAssert.AreEqual(new[] { 6, 1 }, right);
  }

  [TestMethod]
  public void SortsAscendingCountsComparisonsAndPreservesInput()
  {
    int[] input = [3, 1, 2];
    var (result, comparisons) = MergeSorter.Sort(input);
    CollectionAssert.AreEqual(new[] { 1, 2, 3 }, result);
    CollectionAssert.AreEqual(new[] { 3, 1, 2 }, input);
    Assert.AreEqual(3, comparisons);
  }

  [TestMethod]
  public void HandlesDuplicatesNegativesAndBoundarySizes()
  {
    var (result, comparisons) = MergeSorter.Sort([-2, 3, -2, 0]);
    CollectionAssert.AreEqual(new[] { -2, -2, 0, 3 }, result);
    Assert.AreEqual(5, comparisons);
    Assert.AreEqual(0, MergeSorter.Sort([]).comparisonCount);
    Assert.AreEqual(0, MergeSorter.Sort([7]).comparisonCount);
  }

  [TestMethod]
  public void MergeCountsOnlyElementComparisons()
  {
    var (result, comparisons) = MergeSorter.Merge([1, 4], [2, 3]);
    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, result);
    Assert.AreEqual(3, comparisons);
  }
}
