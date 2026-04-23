public class Fight : IBehavior
{
    public void Execute(Robot robot)
    {
        Console.WriteLine("FIGHT");
        var chance = Random.Shared.Next(0, 101);
        if (chance < 5)
            robot.Behavior = new Hacked();
    }
}