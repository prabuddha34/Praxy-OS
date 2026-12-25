using System;
using System.Drawing;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;

namespace Project1
         {
    public static class RPS
         {
        public static void Show()
        {
            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;
            Random random = new Random();
            string result = "";

            while (true)
            {
                 canvas.Clear(Color.Yellow);
                  canvas.DrawString("1 Rock  2 Paper  3 Scissors  0 Exit", font, Color.White, 20, 20);
                canvas.DrawString(result, font, Color.Yellow, 20, 80);
                   canvas.Display();

                   char key = Console.ReadKey(true).KeyChar; 

                if (key == '0') return;
                     if (key < '1' || key > '3') continue;

                int you = key - '1';        
                   int cpu = random.Next(0, 3);

                if (you == cpu) result = "Tie!";
                else if (you == (cpu + 1) % 3) result = "You win!";
                else result = "You lose!";
            }
              }
    }
               }