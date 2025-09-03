using System;

namespace T3;

public class Guage
{
    public int value { get; set; }
    public Guage()
    {
        value = 0;
    }
    public void Enhance()
    {
        if (value + 1! >= 5)
        {
            value += 1;
        }
        else
        {
            System.Console.WriteLine("Value переполнен и уже ялвляеться числом 5!\n Пожалуйста уменьшите его или же закройте програму");
        }
    }
    public void Decrease()
    {
        if (value - 1! <= 0)
        {
            value -= 1;
        }
        else
        {
            System.Console.WriteLine("Value уже являетсья 0 и не моежт пойти меньше нуля\n пожалуйста увеличьте Value или же закройте приложение!");
        }
    }
    public bool Full()
    {
        if (value == 5)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
