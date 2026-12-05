# AlgorithmsAndDataStructures

Учебный проект для задания №1, вариант 14 (.NET 8, MSTest).

Из `src/numbers.txt` программа читает целые числа в диапазоне [-2000; 2000], оставляет числа с цифрами 1 и 6 и выводит результаты двух самостоятельных сортировок. `BubbleSort` сортирует исходный массив по убыванию на месте и считает сравнения C и перестановки M. `MergeSort` возвращает массив по возрастанию и число сравнений элементов.

```sh
dotnet build algorithms-and-data-structures/AlgorithmsAndDataStructures.sln
dotnet test algorithms-and-data-structures/AlgorithmsAndDataStructures.sln
dotnet run --project algorithms-and-data-structures/src
```

Команда `dotnet run` запускает все примеры: BFS, DFS, группировку списка, чтение чисел и обе сортировки.

`src/numbers.txt` — входной файл для демонстрации результатов программы. При сборке он копируется в каталог приложения, откуда его читает `Program.cs`.
