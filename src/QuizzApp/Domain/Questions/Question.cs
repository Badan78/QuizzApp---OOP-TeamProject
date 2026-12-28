using QuizzApp.Domain.Attempts;

namespace QuizzApp.Domain.Questions;
public abstract class Question
{
    public Guid Id{get;}
    public string Text{get;}
    public string Explanation{get;}
    protected Question(Guid id, string text, string explanation)
    {
        if(string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Enuntul intrebarii nu paote fi vid!", nameof(text));
        if(string.IsNullOrWhiteSpace(explanation))
            throw new ArgumentException("Explicatia nu poate fi vida", nameof(explanation));
        Id=id==Guid.Empty ? Guid.NewGuid() : id ;
        Text=text.Trim();
        Explanation=explanation.Trim();
    }
    public abstract bool ValidateAnswer(Answer answer);
    public abstract double Evaluate(Answer? answer);
    public abstract string GetCorrectKeyDisplay();
}