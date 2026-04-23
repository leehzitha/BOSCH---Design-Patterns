using System.Security.Authentication.ExtendedProtection;

public class Walking : IBehavior
{
    public void Execute(Robot robot)
    {
        Console.WriteLine("walking...");
        var chance = Random.Shared.Next(0, 101);
        if (chance < 5)
            robot.Behavior = new Hacked();
        else if (chance < 25) 
            robot.Behavior = new Fight();

    }
}