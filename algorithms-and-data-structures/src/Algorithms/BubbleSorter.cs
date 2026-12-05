namespace AlgorithmsAndDataStructures.Algorithms;

public static class BubbleSorter
{
  public static (int[] sortedNumbers, int comparisonCount, int swapCount) Sort(int[] numbers)
  {
    int C = 0;
    int M = 0;
    for (int i = 0; i < numbers.Length - 1; i++)
    {
      bool swapped = false;

      for (int j = 0; j < numbers.Length - (i + 1); j++)
      {
        C += 1;
        if (numbers[j] < numbers[j + 1])
        {
          int next = numbers[j + 1];
          numbers[j + 1] = numbers[j];
          numbers[j] = next;
          swapped = true;
          M += 1;
        }
      }

      if (!swapped) break;
    }

    return (numbers, C, M);
  }
}
