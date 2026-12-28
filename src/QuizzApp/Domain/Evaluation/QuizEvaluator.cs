using QuizzApp.Domain.Attempts;
using QuizzApp.Domain.Quizzes;

namespace QuizzApp.Domain.Evaluation;

public class QuizEvaluator
{
    public EvaluationResult Evaluate(Quiz quiz, IReadOnlyDictionary<Guid, Answer> answers)
    {
        if(quiz is null)
            throw new ArgumentNullException(nameof(quiz));
        if(answers is null)
            throw new ArgumentNullException(nameof(answers));
        
        var feedbacks = new List<QuestionFeedback>();
        double TotalScore=0.0;

        foreach(var question in quiz.Questions)
        {
            answers.TryGetValue(question.Id, out var givenAnswer);
            double score=givenAnswer is null ? 0.0 : question.Evaluate(givenAnswer);

            var feedback=new QuestionFeedback(question.Id, question.Text, givenAnswer, question.GetCorrectKeyDisplay(), 
                                            question.Explanation, score);
            feedbacks.Add(feedback);  

            TotalScore += score; 
        }
        return new EvaluationResult(TotalScore, quiz.Questions.Count, feedbacks.AsReadOnly());
    }
}