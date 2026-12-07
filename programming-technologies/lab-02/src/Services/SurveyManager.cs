using Lab2_Bogomolov_Var9.Models;
namespace Lab2_Bogomolov_Var9.Services;

public class SurveyManager
{
  private readonly Queue<SurveyResult> _results;
  public SurveyManager(SurveyResult[] results)
  {
    _results = new Queue<SurveyResult>(results);
  }

  public void AddResult(SurveyResult result)
  {
    _results.Enqueue(result);
  }

  public List<SurveyResult> GetAllResults()
  {
    return _results.ToList();
  }

  public List<SurveyResult> GetPositiveResults()
  {
    return _results.Where(result => result.Answer).ToList();
  }

  public List<SurveyResult> GetNegativeResults()
  {
    return _results.Where(result => !result.Answer).ToList();
  }
}