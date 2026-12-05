public static class NumberProcessing
{
  public static List<int> ParseValidNumbers(string[] values, int minNumber, int maxNumber)
  {
    List<int> numbers = new List<int>();
    foreach (string value in values)
    {
      bool isSuccess = int.TryParse(value, out int number);

      if (!isSuccess)
      {
        Console.WriteLine($"Предупреждение: значение '{value}' не является целым числом.");
        continue;
      }

      if (number >= minNumber && number <= maxNumber)
      {
        numbers.Add(number);
      }
      else
      {
        Console.WriteLine($"Предупреждение: число {number} вне диапазона [{minNumber}; {maxNumber}].");
      }

    }
    return numbers;
  }

  public static List<int> FilterByRequiredDigits(
      List<int> numbers,
      char digit1,
      char digit2)
  {
    List<int> filteredNumbers = [];

    foreach (int item in numbers)
    {
      string itemStr = item.ToString();
      if (itemStr.Contains(digit1) && itemStr.Contains(digit2))
      {
        filteredNumbers.Add(item);
      }
    }

    return filteredNumbers;
  }
}