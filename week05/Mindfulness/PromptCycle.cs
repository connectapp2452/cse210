namespace Mindfulness;

internal static class PromptCycle
{
    private static readonly Dictionary<string, List<string>> UsedPrompts = new Dictionary<string, List<string>>();
    private static readonly Random Random = new Random();

    public static string GetNext(string cycleName, IReadOnlyList<string> prompts)
    {
        if (!UsedPrompts.TryGetValue(cycleName, out List<string> unusedPrompts)
            || unusedPrompts.Count == 0)
        {
            unusedPrompts = prompts.ToList();
            UsedPrompts[cycleName] = unusedPrompts;
        }

        int index = Random.Next(unusedPrompts.Count);
        string selectedPrompt = unusedPrompts[index];
        unusedPrompts.RemoveAt(index);
        return selectedPrompt;
    }
}
