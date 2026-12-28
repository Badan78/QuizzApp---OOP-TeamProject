using QuizzApp.Domain.Attempts;

namespace QuizzApp.Domain.Evaluation;

public class EvaluationResult
{
    public double TotalScore{get; }
    public int MaxScore{get; }
    public IReadOnlyList<QuestionFeedback> Feedbacks {get; }
    public string FormatedTotalScore => TotalScore.ToString("0.##");
    public EvaluationResult(double totalScore, int maxScore, IReadOnlyList<QuestionFeedback> feedbacks)
    {
        TotalScore=totalScore;
        MaxScore=maxScore;
        Feedbacks=feedbacks;
    }
}