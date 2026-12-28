using QuizzApp.Domain.Questions;

namespace QuizzApp.Domain.Quizzes;

public class Quiz
{
    private readonly List<Question> _questions = new();
    
    public Guid Id{get; }
    public string Title{get; }
    public QuizStatus Status{get; private set;}
    public IReadOnlyList<Question> Questions =>_questions.AsReadOnly();
    public Quiz(Guid id, string title)
    {
        if(string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Titlul chestionarului nu poate fi vid", nameof(title));
        Id=id==Guid.Empty ? Guid.NewGuid() : id;    
        Title=title.Trim();
        Status=QuizStatus.Draft;
    }

    public void AddQuestion(Question question)
    {
        if(Status != QuizStatus.Draft)
            throw new InvalidOperationException("Nu poti adauga intrebari dupa publicare");
        if(question is null)
            throw new ArgumentNullException(nameof(question), "Intrebarea nu poate fi vida");
        _questions.Add(question);
    }

    public void Publish()
    {
        if(Status == QuizStatus.Published)
            throw new InvalidOperationException("Chestionarul este deja publicat");
        if(_questions.Count==0)
            throw new InvalidOperationException("Chestionarul trebuie sa aiba cel putin o intrebare pentru a fi publicat");    
        Status=QuizStatus.Published;
    }
}