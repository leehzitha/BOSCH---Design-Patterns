using System.Runtime.ExceptionServices;

public class Robot (IBehavior behavior)
{
    public IBehavior Behavior { get; set; } = behavior;

    public void Update()
    {
        for (int i = 0; i < 20; i ++)
        {
            if (i < 9)
                Console.Write($"[0{i+1}] [Robot] ");
            else 
                Console.Write($"[{i+1}] [Robot] ");
            Behavior.Execute(this);
            Thread.Sleep(1000);    
        }
    }
}