public class Scripture
{
    private readonly Reference _reference;
    private readonly List<Word> _words;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = text
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => new Word(word))
            .ToList();
    }

    public void HideRandomWords(int numberOfWords)
    {
        if (numberOfWords < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(numberOfWords));
        }

        List<int> visibleWordIndexes = new List<int>();
        for (int i = 0; i < _words.Count; i++)
        {
            if (!_words[i].IsHidden())
            {
                visibleWordIndexes.Add(i);
            }
        }

        int wordsToHide = Math.Min(numberOfWords, visibleWordIndexes.Count);
        for (int i = 0; i < wordsToHide; i++)
        {
            int randomPosition = Random.Shared.Next(visibleWordIndexes.Count);
            int wordIndex = visibleWordIndexes[randomPosition];
            _words[wordIndex].Hide();
            visibleWordIndexes.RemoveAt(randomPosition);
        }
    }

    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }

        return true;
    }

    public string GetDisplayText()
    {
        string displayedWords = string.Join(" ", _words.Select(word => word.GetDisplayText()));
        return $"{_reference.GetDisplayText()}\n{displayedWords}";
    }
}
