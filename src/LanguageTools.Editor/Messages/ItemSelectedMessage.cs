namespace LanguageTools.Editor.Messages;

public class ItemSelectedMessage<T>(T item)
{
    public T Item { get; } = item;
}