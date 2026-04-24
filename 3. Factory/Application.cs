using System.Runtime.InteropServices;

public class Application (string os, Factory fact)
{
    private string OS { get; set; } = os;
    private Factory Factory { get; set; } = fact;
    
    public void Create()
    {
        Factory.Create(OS);
    }

}