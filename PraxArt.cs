using System;
using System.Drawing;

using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;

namespace Project1
{
    public static class PraxyArt
    {
        private static readonly Random random = new Random();

        public static void Life()
        {
            Canvas canvas = Canvas.GetFullScreen();

            const int cell = 8;
            int cols = canvas.Width / cell;
            int rows = canvas.Height / cell;

            bool[,] grid = new bool[cols, rows];
            bool[,] next = new bool[cols, rows];
            int[,] age = new int[cols, rows];

            Seed(grid, age, cols, rows);

            int generation = 0;
            DateTime lastStep = DateTime.Now;
            bool running = true;

            while (running)
            {
                while (KeyboardManager.TryReadKey(out KeyEvent? key))
                {
                    if (key.Key == Key.Escape)
                    {
                        running = false;
                        break;
                    }

                    if (key.KeyChar == 'r' || key.KeyChar == 'R')
                    {
                        Seed(grid, age, cols, rows);
                        generation = 0;
                    }
                }

                if (!running)
                {
                    break;
                }
                if ((DateTime.Now - lastStep).TotalMilliseconds < 120)
                {
                    continue;
                }

                lastStep = DateTime.Now;

                int alive = 0;

                for (int x = 0; x < cols; x++)
                {
                    for (int y = 0; y < rows; y++)
                    {
                        int neighbours = 0;

                        for (int dx = -1; dx <= 1; dx++)
                        {
                            for (int dy = -1; dy <= 1; dy++)
                            {
                                if (dx == 0 && dy == 0)
                                {
                                    continue;
                                }
                                int nx = (x + dx + cols) % cols;
                                int ny = (y + dy + rows) % rows;

                                if (grid[nx, ny])
                                {
                                    neighbours++;
                                }
                            }
                        }

                        bool lives = grid[x, y]
                            ? (neighbours == 2 || neighbours == 3)
                            : (neighbours == 3);

                        next[x, y] = lives;
                        age[x, y] = lives ? age[x, y] + 1 : 0;

                        if (lives)
                        {
                            alive++;
                        }
                    }
                }

                bool[,] swap = grid;
                grid = next;
                next = swap;

                generation++;
                if (alive < 5)
                {
                    Seed(grid, age, cols, rows);
                    generation = 0;
                }
                canvas.Clear(Color.Black);

                for (int x = 0; x < cols; x++)
                {
                    for (int y = 0; y < rows; y++)
                    {
                        if (!grid[x, y])
                        {
                            continue;
                        }
                        int fade = 200 - age[x, y] * 20;

                        if (fade < 0)
                        {
                            fade = 0;
                        }

                        canvas.DrawFilledRectangle(
                            Color.FromArgb(fade, 255, fade),
                            x * cell, y * cell, cell - 1, cell - 1
                        );
                    }
                }

                canvas.DrawString(
                    "Game of Life | Gen " + generation + " | Alive " + alive +
                    " | R: reseed | Esc: exit",
                    PCScreenFont.DefaultFont,
                    Color.White,
                    8, 8
                );

                canvas.Display();
            }

            Console.Clear();
        }
        private static void Seed(bool[,] grid, int[,] age, int cols, int rows)
        {
            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    grid[x, y] = random.Next(0, 2) == 0; 
                    age[x, y] = 0;
                }
            }
        }
        public static void Matrix()
        {
            Canvas canvas = Canvas.GetFullScreen();

            const int charWidth = 16;
            const int charHeight = 16;
            const int trail = 8;

            int columns = canvas.Width / charWidth;
            int rowCount = canvas.Height / charHeight;

            int[] head = new int[columns];
            int[] speed = new int[columns];

            for (int i = 0; i < columns; i++)
            {
                head[i] = random.Next(-rowCount, 0);
                speed[i] = random.Next(1, 3);
            }

            string glyphs = "01ABCDEF<>/\\|=+*#$%&";
            DateTime lastStep = DateTime.Now;
            bool running = true;

            while (running)
            {
                while (KeyboardManager.TryReadKey(out KeyEvent? key))
                {
                    if (key.Key == Key.Escape)
                    {
                        running = false;
                        break;
                    }
                }

                if (!running)
                {
                    break;
                }

                // About 12 frames per second
                if ((DateTime.Now - lastStep).TotalMilliseconds < 80)
                {
                    continue;
                }

                lastStep = DateTime.Now;

                canvas.Clear(Color.Black);

                for (int c = 0; c < columns; c++)
                {
                    for (int t = 0; t < trail; t++)
                    {
                        int row = head[c] - t;

                        if (row < 0 || row >= rowCount)
                        {
                            continue;
                        }

                        Color color;

                        if (t == 0)
                        {
                            color = Color.White; // bright head
                        }
                        else
                        {
                            int green = 255 - t * 30;

                            if (green < 40)
                            {
                                green = 40;
                            }

                            color = Color.FromArgb(0, green, 0);
                        }

                        string glyph = glyphs[random.Next(0, glyphs.Length)].ToString();

                        canvas.DrawString(
                            glyph,
                            PCScreenFont.DefaultFont,
                            color,
                            c * charWidth, row * charHeight
                        );
                    }

                    head[c] += speed[c];

              
                    if (head[c] - trail > rowCount)
                    {
                        head[c] = random.Next(-10, 0);
                        speed[c] = random.Next(1, 3);
                    }
                }

                canvas.Display();
            }

            Console.Clear();
        }
    }
}