using System.Data.Common;
using System.Formats.Asn1;
using QuizzApp.Domain.Attempts;

namespace QuizzApp.Domain.Evaluation;

public class QuestionFeedback
{
    public Guid QuestionId{get; }
    public string QuestionText{get; }
    public Answer? GivenAnswer{get; }
    public string CorrectKey{get; }
    public string Explanation{get; }
    public double Score{get; }
    public string FormatedScore => Score.ToString("0.##");
    public QuestionFeedback(Guid questionId, string questionText, Answer? givenAnswer, string correctKey,
                            string explanation, double score)
    {
        QuestionId=questionId;
        QuestionText=questionText;
        GivenAnswer=givenAnswer;
        CorrectKey=correctKey;
        Explanation=explanation;
        Score=score;   
    }

}