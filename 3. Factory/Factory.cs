public class Factory ()
{
    private Dictionary<string, Func<IButton>> dict = [];

    public void AddFunc(String key, Func<IButton> func)
    {
        dict.Add(key, func);
    }

    public IButton Create(String key)
    {
        Console.WriteLine($"Generated {key} element!");
        return dict[key].Invoke();  
    }

}