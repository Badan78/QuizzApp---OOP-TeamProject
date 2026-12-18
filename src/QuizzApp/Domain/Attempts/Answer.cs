namespace QuizzApp.Domain.Attempts;
public abstract class Answer
{
    public Guid QuestionId{get;}
    public Answer(Guid questionId)
    {
        if(questionId==Guid.Empty)
            throw new ArgumentException ("QuestionId nu are voie sa fie gol!", nameof(questionId));
        QuestionId=questionId;
    }
}