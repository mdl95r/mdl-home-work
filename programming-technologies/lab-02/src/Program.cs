using Lab2_Bogomolov_Var9.Data;
using Lab2_Bogomolov_Var9.Services;
using Lab2_Bogomolov_Var9.Models;

var results = MockData.Results;

foreach (var surveyItem in results)
{
  var respondent = surveyItem.Respondent;
  string name = $"{respondent.LastName} {respondent.FirstName}";
  string answer = surveyItem.Answer ? "Да" : "Нет";
  Console.WriteLine($"{name} — {respondent.Age} — {respondent.Education} — {answer}");
}

var manager = new SurveyManager(MockData.Results);

void PrintResults(string title, List<SurveyResult> results)
{
    Console.WriteLine($"\n{title} ({results.Count})");

    foreach (var result in results)
    {
        var respondent = result.Respondent;
        string answer = result.Answer ? "Да" : "Нет";

        Console.WriteLine($"{respondent.LastName} {respondent.FirstName} — {answer}");
    }
}

// 1. Получение всех результатов
PrintResults("Все результаты", manager.GetAllResults());

// 2. Получение положительных результатов
PrintResults("Получение положительных результатов", manager.GetPositiveResults());

// 3. Получение отрицательных результатов
PrintResults("Получение положительных результатов", manager.GetNegativeResults());

// 4. Добавление нового результата
var newResult = new SurveyResult
{
    Respondent = new Respondent
    {
        LastName = "Смирнова",
        FirstName = "Елена",
        Patronymic = "Александровна",
        Gender = Gender.Female,
        Age = 32,
        Education = Education.Higher
    },
    Question = "Пользуетесь ли вы общественным транспортом?",
    Answer = true
};

manager.AddResult(newResult);

PrintResults("Положительные ответы после добавления", manager.GetPositiveResults());

// 5. Проверка результатов после добавления
PrintResults("Проверка результатов после добавления", manager.GetAllResults());

// 6. Проверка защиты внутренней очереди
var resultsCopy = manager.GetAllResults();
resultsCopy.Clear();
PrintResults("Проверка результатов после добавления", resultsCopy);
PrintResults("Внутренняя очередь после очистки копии", manager.GetAllResults());