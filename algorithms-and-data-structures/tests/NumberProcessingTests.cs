using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgorithmsAndDataStructures.Tests;

[TestClass]
public class NumberProcessingTests
{
  [TestMethod]
  public void ParsesInclusiveBoundsAndSkipsInvalidValues()
  {
    List<int> result = NumberProcessing.ParseValidNumbers(
        ["-2000", "2000", "-2001", "2001", "abc", "16", "16"], -2000, 2000);
    CollectionAssert.AreEqual(new[] { -2000, 2000, 16, 16 }, result);
  }

  [TestMethod]
  public void FiltersBothDigitsIncludingNegativeValuesAndPreservesOrder()
  {
    List<int> input = [16, 61, -160, 106, 6, 1, 166, 16];
    List<int> result = NumberProcessing.FilterByRequiredDigits(input, '1', '6');
    CollectionAssert.AreEqual(new[] { 16, 61, -160, 106, 166, 16 }, result);
    CollectionAssert.AreEqual(new[] { 16, 61, -160, 106, 6, 1, 166, 16 }, input);
    CollectionAssert.AreEqual(Array.Empty<int>(), NumberProcessing.FilterByRequiredDigits([], '1', '6'));
  }

  [TestMethod]
  public void DeployedNumbersFileCanBeReadAndParsed()
  {
    string path = Path.Combine(AppContext.BaseDirectory, "numbers.txt");
    Assert.IsTrue(File.Exists(path));
    string[] values = File.ReadAllText(path).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    CollectionAssert.AreEqual(new[] { 16, 25, 61, 100, 156, 42, -160, 111, 666, 2000 },
        NumberProcessing.ParseValidNumbers(values, -2000, 2000));
  }
}
