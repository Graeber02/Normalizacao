public class TextService
{
    private readonly ITextRepository _repo;

    public TextService(ITextRepository repo)
    {
        _repo = repo;
    }

    public string NormalizeText(string text)
    {
        return _repo.Normalize(text);
    }
}