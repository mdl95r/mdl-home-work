namespace Lab2_Bogomolov_Var9.Models;

public class SurveyResult
{
  public bool Answer { get; set; }
  public string Question { get; set; }
  public Respondent Respondent { get; set; }
}