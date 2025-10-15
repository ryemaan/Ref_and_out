using Ref_and_out;
using System;
internal class Conclusion
{
    private static void Main(string[] args)
    {
        int x = 6;
        int y = 17;
        Update update = new Update();
        update.Refonly(ref x, ref y);
        Console.WriteLine(x);
        Console.WriteLine(y);
    }
}