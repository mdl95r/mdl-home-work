using AlgorithmsAndDataStructures.Algorithms;

Dictionary<string, List<string>> graph = new()
{
    ["A"] = ["B", "C"],
    ["B"] = ["C", "D"],
    ["C"] = [],
    ["D"] = [],
};

GraphAlgorithms.BFS(graph, "A");
GraphAlgorithms.DFS(graph, "A");

List<int> numbers = new([0, -3, -4, 7, 2]);
List<int> resultsNumbers  = ListPractice.GroupEvenThenOdd(numbers);
Console.WriteLine($"Исходный: {string.Join(", ", numbers)}");
Console.WriteLine($"Результат: {string.Join(", ", resultsNumbers)}");
Console.WriteLine($"Исходный: Count={numbers.Count}, Capacity={numbers.Capacity}");
Console.WriteLine($"Результат: Count={resultsNumbers.Count}, Capacity={resultsNumbers.Capacity}");

string filePath = Path.Combine(AppContext.BaseDirectory, "numbers.txt");
string content = File.ReadAllText(filePath);
string[] values = content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

const int minNumber = -2000;
const int maxNumber = 2000;
const char requiredDigit1 = '1';
const char requiredDigit2 = '6';

List<int> parsedNumbers = NumberProcessing.ParseValidNumbers(values, minNumber, maxNumber);
List<int> filteredNumbers = NumberProcessing.FilterByRequiredDigits(parsedNumbers, requiredDigit1, requiredDigit2);

var (sortedNumber, comparisonCount, swapCount) = BubbleSorter.Sort(filteredNumbers.ToArray());

int N = filteredNumbers.Count;

Console.WriteLine($"Исходные: {string.Join(", ", filteredNumbers)}");
Console.WriteLine($"После Bubble Sort: {string.Join(", ", sortedNumber)}");

if (N > 0)
{
  double comparisonsPerElement = (double)comparisonCount / N;
  double swapsPerElement = (double)swapCount / N;

  Console.WriteLine($"Сравнений (C): {comparisonCount}");
  Console.WriteLine($"Обменов (M): {swapCount}");
  Console.WriteLine($"C/N (сравнений на элемент): {comparisonsPerElement:F2}");
  Console.WriteLine($"M/N (обменов на элемент): {swapsPerElement:F2}");
}
else
{
  Console.WriteLine("Показатели не определены: массив пуст.");
}

var (result, comparisonMergeSortCount) = MergeSorter.Sort(filteredNumbers.ToArray());
Console.WriteLine($"Сравнений Merge Sort: {comparisonMergeSortCount}");
Console.WriteLine($"Исходные: {string.Join(", ", filteredNumbers)}");
Console.WriteLine($"После Merge Sort: {string.Join(", ", result)}");