namespace AlgorithmsAndDataStructures.Algorithms;

public static class MergeSorter
{
  public static (int[] Left, int[] Right) Split(int[] numbers)
  {
    int middle = numbers.Length / 2;

    int[] left = numbers[..middle];
    int[] right = numbers[middle..];

    return (left, right);
  }

  public static (int[] resultNumbers, int comparisonCount) Sort(int[] numbers)
  {
    if (numbers.Length <= 1)
    {
      return (numbers, 0);
    }

    var (splitLeft, splitRight) = Split(numbers);

    var (sortedLeft, leftComparisons) = Sort(splitLeft);
    var (sortedRight, rightComparisons) = Sort(splitRight);

    var (mergedNumbers, mergeComparisons) = Merge(sortedLeft, sortedRight);

    return (mergedNumbers, leftComparisons + rightComparisons + mergeComparisons);
  }

  public static (int[] resultNumbers, int comparisonCount) Merge(int[] left, int[] right)
  {
    int[] result = new int[left.Length + right.Length];
    int i = 0;
    int j = 0;
    int k = 0;
    int comparisonCount = 0;

    while (i < left.Length && j < right.Length)
    {
      comparisonCount += 1;
      if (left[i] <= right[j])
      {
        result[k] = left[i];
        k += 1;
        i += 1;
      }
      else
      {
        result[k] = right[j];
        k += 1;
        j += 1;
      }
    }

    while (i < left.Length)
    {
      result[k] = left[i];
      i += 1;
      k += 1;
    }

    while (j < right.Length)
    {
      result[k] = right[j];
      j += 1;
      k += 1;
    }

    return (result, comparisonCount);
  }
}
