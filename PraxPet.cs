using System;
using System.IO;

namespace Project1
{
    // PraxyPet: a tiny Tamagotchi that lives inside PraxyOS.
    // Stats go down as real time passes and are saved to /mnt/pet.txt.
    public class PraxyPet
    {
        private const string SavePath = "/mnt/pet.txt";
        private const int MaxAwayMinutes = 240; // the pet never dies, it just gets very sad

        private readonly Action<string> write;
        private readonly Func<string, string> read;
        private readonly bool canSave;

        private string name = "Praxy";
        private int food = 80;
        private int fun = 80;
        private int energy = 80;
        private int coins = 0;
        private int ageMinutes = 0;
        private DateTime lastUpdate;

        private readonly Random random = new Random();

        // Entry point used by the kernel: PraxyPet.StartPet(...)
        public static void StartPet(Action<string> write, Func<string, string> read, bool canSave)
        {
            PraxyPet pet = new PraxyPet(write, read, canSave);
            pet.Run();
        }

        public PraxyPet(Action<string> write, Func<string, string> read, bool canSave)
        {
            this.write = write;
            this.read = read;
            this.canSave = canSave;
            lastUpdate = DateTime.Now;
        }

        // MAIN LOOP

        public void Run()
        {
            bool loaded = Load();

            write("----------------------------------------");
            write("               PRAXYPET");
            write("----------------------------------------");

            if (!loaded)
            {
                write("A wild egg hatches in your OS!");
                string typed = read("Name your pet: ").Trim();

                if (typed.Length > 0)
                {
                    name = typed.Length > 12 ? typed.Substring(0, 12) : typed;
                }

                write(name + " says hello!");
                Save();
            }
            else
            {
                Tick();
                write("Welcome back! " + name + " missed you.");
            }

            ShowStatus();
            ShowHelp();

            while (true)
            {
                string cmd = read("\n[" + name + "] > ").Trim().ToLower();

                Tick();

                if (cmd == "quit" || cmd == "exit" || cmd == "q")
                {
                    Save();
                    write("Bye! " + name + " will be waiting.");
                    return;
                }
                else if (cmd == "feed" || cmd == "f")
                {
                    Feed();
                }
                else if (cmd == "play" || cmd == "p")
                {
                    Play();
                }
                else if (cmd == "sleep" || cmd == "s")
                {
                    Sleep();
                }
                else if (cmd == "game" || cmd == "g")
                {
                    MiniGame();
                }
                else if (cmd == "status" || cmd == "st" || cmd == "")
                {
                    ShowStatus();
                }
                else if (cmd.StartsWith("name "))
                {
                    string n = cmd.Substring(5).Trim();

                    if (n.Length > 0)
                    {
                        name = n.Length > 12 ? n.Substring(0, 12) : n;
                        write("Your pet is now called " + name + ".");
                    }
                }
                else if (cmd == "help" || cmd == "h" || cmd == "?")
                {
                    ShowHelp();
                }
                else
                {
                    write("Unknown command. Type 'help'.");
                }

                Save();
            }
        }

        // TIME

        // Lowers stats based on real time since the last update.
        private void Tick()
        {
            DateTime now = DateTime.Now;
            double elapsed = (now - lastUpdate).TotalMinutes;

            if (elapsed < 0)
            {
                elapsed = 0;
            }

            int minutes = (int)elapsed;

            if (minutes > MaxAwayMinutes)
            {
                minutes = MaxAwayMinutes;
            }

            if (minutes >= 1)
            {
                food = Clamp(food - minutes * 2);
                fun = Clamp(fun - minutes);
                energy = Clamp(energy - minutes);
                ageMinutes += minutes;
                lastUpdate = now;
            }
        }

        private int Clamp(int value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }

        // ACTIONS

        private void Feed()
        {
            if (food >= 95)
            {
                write(name + " is too full to eat!");
                return;
            }

            string[] meals = { "a juicy byte burger", "some RAM chips", "a bowl of binary noodles", "a cookie.exe" };
            string meal = meals[random.Next(0, meals.Length)];

            food = Clamp(food + 30);
            write(name + " munches " + meal + ". Yum!");
            ShowFace();
        }

        private void Play()
        {
            if (energy < 15)
            {
                write(name + " is too tired to play. Let it sleep!");
                return;
            }

            fun = Clamp(fun + 25);
            energy = Clamp(energy - 15);
            food = Clamp(food - 8);
            coins += 2;

            write(name + " plays around happily! (+2 coins)");
            ShowFace();
        }

        private void Sleep()
        {
            if (energy >= 90)
            {
                write(name + " isn't sleepy.");
                return;
            }

            energy = Clamp(energy + 45);
            food = Clamp(food - 10);

            write("Zzz... " + name + " takes a nap and wakes up refreshed.");
            ShowFace();
        }

        // Guess a number 1-5 to win coins.
        private void MiniGame()
        {
            if (energy < 10)
            {
                write(name + " is too tired for games.");
                return;
            }

            int secret = random.Next(1, 6);
            string answer = read(name + " hides a treat in box 1-5. Which one? ").Trim();

            int guess;

            if (!int.TryParse(answer, out guess))
            {
                write("That's not a number!");
                return;
            }

            energy = Clamp(energy - 8);

            if (guess == secret)
            {
                coins += 10;
                fun = Clamp(fun + 20);
                write("Found it! " + name + " cheers! (+10 coins)");
            }
            else
            {
                fun = Clamp(fun + 5);
                write("Nope, it was box " + secret + ". Better luck next time!");
            }
        }

        // DISPLAY

        private string Mood()
        {
            int average = (food + fun + energy) / 3;

            if (food < 15) return "STARVING";
            if (energy < 15) return "EXHAUSTED";
            if (average >= 75) return "HAPPY";
            if (average >= 50) return "OK";
            if (average >= 30) return "SAD";
            return "MISERABLE";
        }

        private void ShowFace()
        {
            string mood = Mood();

            if (mood == "HAPPY")
            {
                write("   (^_^)   ");
            }
            else if (mood == "OK")
            {
                write("   (-_-)   ");
            }
            else if (mood == "SAD")
            {
                write("   (T_T)   ");
            }
            else if (mood == "STARVING")
            {
                write("   (O_O)  feed me...");
            }
            else if (mood == "EXHAUSTED")
            {
                write("   (-.-)zZ ");
            }
            else
            {
                write("   (x_x)   ");
            }
        }

        private string Bar(int value)
        {
            int filled = value / 10;
            string bar = "[";

            for (int i = 0; i < 10; i++)
            {
                bar += i < filled ? "#" : "-";
            }

            return bar + "] " + value + "%";
        }

        private void ShowStatus()
        {
            write("");
            write("  Name   : " + name);
            write("  Age    : " + ageMinutes + " min");
            write("  Mood   : " + Mood());
            write("  Food   : " + Bar(food));
            write("  Fun    : " + Bar(fun));
            write("  Energy : " + Bar(energy));
            write("  Coins  : " + coins);
            ShowFace();
        }

        private void ShowHelp()
        {
            write("");
            write("Commands:");
            write("  feed   - give food");
            write("  play   - play together (costs energy, earns coins)");
            write("  sleep  - take a nap");
            write("  game   - guess the hidden treat");
            write("  status - show stats");
            write("  name X - rename your pet");
            write("  quit   - save and leave");
        }

        // SAVE / LOAD

        private void Save()
        {
            if (!canSave)
            {
                return;
            }

            try
            {
                string data = name + "|" + food + "|" + fun + "|" + energy + "|" +
                              coins + "|" + ageMinutes + "|" + lastUpdate.Ticks;

                File.WriteAllText(SavePath, data);
            }
            catch (Exception ex)
            {
                write("Could not save pet: " + ex.Message);
            }
        }

        private bool Load()
        {
            if (!canSave)
            {
                write("(No filesystem: progress will not be saved.)");
                return false;
            }

            try
            {
                if (!File.Exists(SavePath))
                {
                    return false;
                }

                string[] parts = File.ReadAllText(SavePath).Trim().Split('|');

                if (parts.Length != 7)
                {
                    return false;
                }

                int f, fu, e, c, a;
                long ticks;

                if (!int.TryParse(parts[1], out f) ||
                    !int.TryParse(parts[2], out fu) ||
                    !int.TryParse(parts[3], out e) ||
                    !int.TryParse(parts[4], out c) ||
                    !int.TryParse(parts[5], out a) ||
                    !long.TryParse(parts[6], out ticks))
                {
                    return false;
                }

                name = parts[0];
                food = Clamp(f);
                fun = Clamp(fu);
                energy = Clamp(e);
                coins = c;
                ageMinutes = a;
                lastUpdate = new DateTime(ticks);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}