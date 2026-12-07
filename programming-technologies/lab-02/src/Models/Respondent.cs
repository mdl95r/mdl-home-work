namespace Lab2_Bogomolov_Var9.Models;

public enum Gender
{
  Male,
  Female,
}

public enum Education
{
  BasicGeneral,
  SecondaryGeneral,
  SecondaryVocational,
  Higher,
}
public class Respondent
{
  public string LastName { get; set; }
  public string FirstName { get; set; }
  public string Patronymic { get; set; }
  public Gender Gender { get; set; }
  public int Age { get; set; }
  public Education Education { get; set; }
}
