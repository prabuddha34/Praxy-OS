using System;
using System.Drawing;
using System.Threading;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;

namespace Project1
{
    public static class CatchBox
    {
        //catch a box where the box will be there anywheere and we can click it to get points 
        public static void Show()
        {
            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;
            int score = 0;
            Random random = new Random();

            //initial box position!s
            int boxX = 200, boxY = 150;
            while (score < 10)
            {
                int x = (int)MouseManager.X;
                int y = (int)MouseManager.Y;
                if(MouseManager.LeftButton &&x>= boxX && x <= boxX + 50 && y >= boxY && y <= boxY + 50)
                {
                    score++;
                    boxX = random.Next(0, 500);
                    boxY = random.Next(60, 400);
                } 
                canvas.Clear(Color.Pink);
                canvas.DrawString("Score: " + score + " / 10", font, Color.White, 10, 10);
                canvas.DrawFilledRectangle(Color.Red, boxX, boxY, 50, 50);
                canvas.DrawFilledCircle(Color.White, x, y, 6);
                canvas.Display();
                Thread.Sleep(16);


            }
            
        }
        }
    }