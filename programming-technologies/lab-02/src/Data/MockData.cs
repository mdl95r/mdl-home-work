using Lab2_Bogomolov_Var9.Models;

namespace Lab2_Bogomolov_Var9.Data;

public static class MockData
{
  public static SurveyResult[] Results { get; } =
  {
    new SurveyResult
    {
        Respondent = new Respondent
        {
            LastName = "Иванов",
            FirstName = "Александр",
            Patronymic = "Сергеевич",
            Gender = Gender.Male,
            Age = 28,
            Education = Education.Higher
        },
        Question = "Пользуетесь ли вы общественным транспортом?",
        Answer = true
    },
    new SurveyResult
    {
        Respondent = new Respondent
        {
            LastName = "Петрова",
            FirstName = "Анна",
            Patronymic = "Олеговна",
            Gender = Gender.Female,
            Age = 24,
            Education = Education.SecondaryVocational
        },
        Question = "Пользуетесь ли вы общественным транспортом?",
        Answer = false
    },
    new SurveyResult
    {
        Respondent = new Respondent
        {
            LastName = "Сидоров",
            FirstName = "Дмитрий",
            Patronymic = "Андреевич",
            Gender = Gender.Male,
            Age = 35,
            Education = Education.SecondaryGeneral
        },
        Question = "Пользуетесь ли вы общественным транспортом?",
        Answer = true
    }
  };
}