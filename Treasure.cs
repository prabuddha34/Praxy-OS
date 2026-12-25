using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using System;
using System.Drawing;
using System.Threading;

namespace Project1
{
    public static class Treasure
    {
        public static void Show()
        {
            //any box could contain the treasure so find it !
            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;
            Random random = new Random();
            int treasureBox = random.Next(1, 4); //GET THE three numbers!
            bool wasDown = true;

            while (true)
            {
                int x = (int)MouseManager.X;
                int y = (int)MouseManager.Y;
                bool isDown = MouseManager.LeftButton;

                if (isDown && !wasDown)
                {
                    int BOX = 0;
                    if (y >= 80 && y <= 180)
                    {
                             if (x >= 50 && x <= 150) BOX = 1;
                         else if (x >= 200 && x <= 300) BOX = 2;
                        else if (x >= 350 && x <= 450) BOX = 3;
                    }

                    if (x >= 50 && x <= 150 && y >= 220 && y <= 270) return;

                    if (BOX == treasureBox)
                        {
                        canvas.Clear(Color.Green);
                        canvas.DrawString("You found the treasure!", font, Color.White, 20, 20);
                        canvas.Display();
                        Thread.Sleep(2000);
                        return;
                    }
                    else if (BOX != 0)
                           {
                        canvas.Clear(Color.Red);
                        canvas.DrawString("Wrong box! Try again.", font, Color.White, 20, 20);
                canvas.Display();
                        Thread.Sleep(2000);
                    }
                }
                wasDown = isDown;
                canvas.Clear(Color.Gray);
                canvas.DrawString("Find the treasure!", font, Color.White, 20, 20);
                canvas.DrawFilledRectangle(Color.Orange, 50, 80, 100, 100);
                canvas.DrawFilledRectangle(Color.Orange, 200, 80, 100, 100);
                canvas.DrawFilledRectangle(Color.Orange, 350, 80, 100, 100);
                canvas.DrawFilledRectangle(Color.Blue, 50, 220, 100, 50);
                canvas.DrawString("Exit", font, Color.White, 68, 229);
                canvas.DrawFilledCircle(Color.White, x, y, 6); 
                canvas.Display();
                Thread.Sleep(16);
                     }
             }
             } 
}