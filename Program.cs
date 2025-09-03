using T3;

while (true)
{
    Guage gu = new Guage();
    string a = Console.ReadLine();
    if (a == "p")
    {
        gu.Enhance();
        System.Console.WriteLine("Value + 1");
    }
    if (a == "m")
    {
        gu.Decrease();
        System.Console.WriteLine("Value - 1");
    }
    if (a == "f")
    {
        System.Console.WriteLine($"Value is under 5? {gu.Full()}");
    }
    if (a == "q")
    {
        System.Console.WriteLine("You checked!");
        break;
    }
}

