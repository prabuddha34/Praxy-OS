using System;
namespace Project1
{   public static class Pager
    {
        public static void Show(string text)
        {
            const int pageLines = 20; //lines per page it us the max that can be shown at a single time!
            const int width = 80;     
            int shown = 0; //it is the number of lines that have been shown so far
            foreach (string line in text.Split('\n'))
            {
                string rest = line.TrimEnd('\r');
                do
                {
                    if (shown == pageLines)
                    {
                        Console.Write("----------------------------------- Press any key for more q to quit -------------------------------------------------");
                        char key = Console.ReadKey(true).KeyChar;
                        Console.WriteLine();
                        if (key == 'q') return; //to stop it is like a flag to stop therw!
                        shown = 0;
                    } //so see i am mainly trying to say that i would dsiplay the message that is still there then press any key to get infromation i know this is not havig the mouse still but it is a good compreomsie
                    int length = Math.Min(width, rest.Length);
                    Console.WriteLine(rest.Substring(0, length));
                    rest = rest.Substring(length);
                    shown++;
                } while (rest.Length > 0); //if the rest is still there then it would be showing till all is done 
            }
        }
    }
}