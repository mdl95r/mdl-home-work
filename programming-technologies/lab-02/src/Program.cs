using Lab2_Bogomolov_Var9.Data;

var results = MockData.Results;

foreach (var surveyItem in results)
{
  var respondent = surveyItem.Respondent;
  string name = $"{respondent.LastName} {respondent.FirstName}";
  string answer = surveyItem.Answer ? "Да" : "Нет";
  Console.WriteLine($"{name} — {respondent.Age} — {respondent.Education} — {answer}");
}