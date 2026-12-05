using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgorithmsAndDataStructures.Tests;

[TestClass]
public class ListPracticeTests
{
  [TestMethod]
  public void GroupsMixedValuesStablyWithoutChangingSource()
  {
    List<int> source = [3, -2, 0, -3, 4, 1];
    List<int> result = ListPractice.GroupEvenThenOdd(source);
    CollectionAssert.AreEqual(new[] { -2, 0, 4, 3, -3, 1 }, result);
    CollectionAssert.AreEqual(new[] { 3, -2, 0, -3, 4, 1 }, source);
    Assert.AreNotSame(source, result);
  }

  [TestMethod]
  public void HandlesOnlyEvenOnlyOddAndEmptyLists()
  {
    CollectionAssert.AreEqual(new[] { 0, -4, 2 }, ListPractice.GroupEvenThenOdd([0, -4, 2]));
    CollectionAssert.AreEqual(new[] { -3, 1, 5 }, ListPractice.GroupEvenThenOdd([-3, 1, 5]));
    CollectionAssert.AreEqual(Array.Empty<int>(), ListPractice.GroupEvenThenOdd([]));
  }
}
