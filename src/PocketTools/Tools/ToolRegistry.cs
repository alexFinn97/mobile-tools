namespace PocketTools.Tools;

/// <summary>All registered tools, collected from DI.</summary>
public sealed class ToolRegistry(IEnumerable<ITool> tools)
{
    public IReadOnlyList<ITool> All { get; } = tools.OrderBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

    public ITool? Find(string id) => All.FirstOrDefault(t => t.Id == id);

    /// <summary>Tools whose name, description or keywords contain every word of the query.</summary>
    public IEnumerable<ITool> Search(string? query)
    {
        var words = (query ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0)
        {
            return All;
        }

        return All.Where(tool =>
        {
            var haystack = string.Join(' ', [tool.Name, tool.Description, .. tool.Keywords]);
            return words.All(w => haystack.Contains(w, StringComparison.CurrentCultureIgnoreCase));
        });
    }
}
