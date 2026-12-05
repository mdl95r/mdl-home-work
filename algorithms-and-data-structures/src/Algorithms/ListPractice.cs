public static class ListPractice
{
  public static List<int> GroupEvenThenOdd(List<int> numbers)
  {
    List<int> result = new();

    foreach (int number in numbers)
    {
      if (number % 2 == 0)
      {
        result.Add(number);
      }
    }

    foreach (int number in numbers)
    {
      if (number % 2 != 0)
      {
        result.Add(number);
      }
    }

    return result;
  }
}