
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Network;
using Cosmos.Kernel.System.Storage;
using Cosmos.Network.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Sys = Cosmos.Kernel.System;

namespace Project1
{
    public class Kernel : Sys.Kernel
    {
        private const string Version = "v11.45";
        private const int BoxWidth = 58;
        private DateTime bootTime;

        private bool fileSystemReady = false;

        //getting the file system!

        private void fileSystem()
        {
            Console.WriteLine("Checking storage devices...");

            Console.WriteLine("Devices found: " + StorageManager.Devices.Count);
            Console.WriteLine("Partitions found: " + StorageManager.Partitions.Count);

            IBlockDevice? disk = StorageManager.PrimaryDevice;

            if (disk == null)
            {
                Console.WriteLine("No disk device detected!");
                return;
            }

            FatFileSystemType fat = new();

            if (!VfsManager.RegisterFileSystem("fat", fat))
            {
                Console.WriteLine("FAT registration failed!");
                return;
            }

            var partitions = StorageManager.GetPartitions(disk);
            bool newPartitionCreated = false;

            if (!Gpt.IsGpt(disk) && !Mbr.IsMbr(disk))
            {
                Console.WriteLine("No partition table found. Creating GPT...");
                Gpt.Create(disk);
            }

            if (partitions.Count == 0)
            {
                Console.WriteLine("Creating a new partition...");

                ulong startSector = 2048;
                ulong sectorCount = disk.BlockCount - startSector - 34;

                bool created = PartitionManager.Create(
                    disk,
                    startSector: startSector,
                    sectorCount: sectorCount,
                    mbrSystemId: 0x0C,
                    gptType: Gpt.BasicDataPartitionType
                );

                if (!created)
                {
                    Console.WriteLine("Partition creation failed!");
                    return;
                }

                StorageManager.RescanPartitions(disk);

                partitions = StorageManager.GetPartitions(disk);
                newPartitionCreated = true;

                Console.WriteLine("Partition created successfully!");
            }

            if (partitions.Count == 0)
            {
                Console.WriteLine("No usable partition found!");
                return;
            }

            if (newPartitionCreated)
            {
                Console.WriteLine("Formatting partition as FAT32...");

                FatFormatOptions options = new()
                {
                    Type = FatType.Fat32,
                    VolumeLabel = "PRAXYOS    "
                };

                if (!VfsManager.TryFormat("fat", partitions[0], options))
                {
                    Console.WriteLine("FAT32 formatting failed!");
                    return;
                }

                Console.WriteLine("FAT32 formatting successful!");
            }

            Console.WriteLine("Mounting filesystem...");

            if (VfsManager.TryMount(
                "fat",
                partitions[0],
                MountFlags.None,
                "/mnt",
                out VfsMount? mount))
            {
                Console.WriteLine("Filesystem mounted at /mnt");
                fileSystemReady = true;
            }
            else
            {
                Console.WriteLine("Could not mount FAT filesystem!");
                Console.WriteLine("The existing partition may not contain a FAT filesystem.");
            }
        }

        private static void BoxLine(string text = "")
        {
            Console.WriteLine("║" + text.PadRight(BoxWidth) + "║");
        }

        private static void ShowSysInfo()
        {
            string bar = new string('═', BoxWidth);

            Console.Clear();
            Console.WriteLine("╔" + bar + "╗");
            BoxLine("   ██████╗ ██████╗  █████╗ ██╗  ██╗██╗   ██╗ ██████╗");
            BoxLine("   ██╔══██╗██╔══██╗██╔══██╗╚██╗██╔╝╚██╗ ██╔╝██╔═══██╗");
            BoxLine("   ██████╔╝██████╔╝███████║ ╚███╔╝  ╚████╔╝ ██║   ██║");
            BoxLine("   ██╔═══╝ ██╔══██╗██╔══██║ ██╔██╗   ╚██╔╝  ██║   ██║");
            BoxLine("   ██║     ██║  ██║██║  ██║██╔╝ ██╗   ██║   ╚██████╔╝");
            BoxLine("   ╚═╝     ╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═╝   ╚═╝    ╚═════╝");
            BoxLine();
            BoxLine("                 SYSTEM INFORMATION");
            Console.WriteLine("╠" + bar + "╣");
            BoxLine("  OPERATING SYSTEM");
            BoxLine("  Name             : PraxyOS");
            BoxLine("  Version          : " + Version);
            BoxLine("  Status           : Running");
            BoxLine("  DEVELOPMENT");
            BoxLine("  Language         : C#");
            BoxLine("  Framework        : Cosmos");
            BoxLine("  Architecture     : x86_64");
            Console.WriteLine("╠" + bar + "╣");
            BoxLine("  Built with curiosity. Developed with passion.");
            BoxLine("                      PraxyOS");
            Console.WriteLine("╚" + bar + "╝");
        }

        public void numberGuessingGame()
        {
            Random random = new Random();
            int numberToGuess = random.Next(1, 101);
            int userGuess = 0;
            Console.WriteLine("Welcome to the Number Guessing Game!");
            Console.WriteLine("I'm thinking of a number between 1 and 100. Can you guess it?");
            while (userGuess != numberToGuess)
            {
                Console.Write("Enter your guess: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out userGuess))
                {
                    if (userGuess < numberToGuess)
                    {
                        Console.WriteLine("Too low! Try again.");
                    }
                    else if (userGuess > numberToGuess)
                    {
                        Console.WriteLine("Too high! Try again.");
                    }
                    else
                    {
                        Console.WriteLine("Congratulations! You've guessed the number!");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
        }
        public void cointToss()
        {
            //so let 1-->be head and 2--> be the tails 
            

            //random use from 1 to 2 for the AI and if i guess correct I wins!

            int random_choice_by_AI = new Random().Next(1, 3); //getting the random number 1 or 2

            //take the user input 
            Console.WriteLine("Welcome to the Coin Toss Game!");
            Console.WriteLine("Guess the outcome of the coin toss:");
            Console.WriteLine("Enter 1 for Heads or 2 for Tails:");
            int a = int.Parse(Console.ReadLine());

            if(a == random_choice_by_AI)
            {
                Console.WriteLine("You won the coin toss game!");
            }
            else
            {
                Console.WriteLine("You lost the coin toss game!");
            }
        }

        public void ClearHistory()
        {
            history.Clear();
            Console.WriteLine("Command history cleared.");
        }
        public void playQuiz()
        {
            Console.WriteLine("Welcome to the Quiz Game!");
            Console.WriteLine("Question: What is the capital of France?");
            Console.Write("Your answer: ");
            string answer = Console.ReadLine()?.Trim().ToLower();
            if (answer == "paris")
            {
                Console.WriteLine("Correct! You win!");
            }
            else
            {
                Console.WriteLine("Incorrect. The correct answer is Paris.");
            }
            //i think i should add more questions

            Console.WriteLine("Question: What is the largest planet in our solar system?");
            Console.Write("Your answer: ");
            answer = Console.ReadLine()?.Trim().ToLower();
            if (answer == "jupiter")Console.WriteLine("Correct! You win!");
            else Console.WriteLine("Incorrect. The correct answer is Jupiter.");

            Console.WriteLine("Question: What is the chemical symbol for gold?");
            Console.Write("Your answer: ");
            answer = Console.ReadLine()?.Trim().ToLower();
                if(answer == "au") Console.WriteLine("Correct! You win!");
            else Console.WriteLine("Incorrect. The correct answer is Au.");

            Console.WriteLine("Question: What is the capital of Japan?");
            Console.Write("Your answer: ");
            answer = Console.ReadLine()?.Trim().ToLower();
            if (answer == "tokyo") Console.WriteLine("Correct! You win!");
            else Console.WriteLine("Incorrect. The correct answer is Tokyoq ");

            Console.WriteLine("Question: What is the largest ocean on Earth?");
            Console.Write("Your answer: ");
            answer = Console.ReadLine()?.Trim().ToLower();
             if(answer == "pacific ocean") Console.WriteLine("Correct! You win!");
             else Console.WriteLine("Incorrect. The correct answer is Pacific Ocean.");
        }

        public void playTicTacToe()
        {
            //show the empty grid for now 
            Console.WriteLine("Welcome to Tic-Tac-Toe!");
            //so i will be using (x,y) to get the which cell i am targtting and it will be human vs human as it is much easy to do

            ///2d array used eill be there after that i will use the loop to continue till the game ends!
            ///
            char[,] board = new char[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board[i, j] = '.';
                }
            }
            //shows them

            //x turn 
            char moves1 = 'X';
            int moves = 0;
            while (moves < 9) //as 3*3 gives =9 values to work on 
            {
                //here show the board
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine(board[0, j] + " " + board[1, j] + " " + board[2, j]);
                }

                //get the coordinates man 
                Console.WriteLine(moves1 + "x:");
                int.TryParse(Console.ReadLine(), out int x);

                Console.WriteLine(moves1 + "y:");
                int.TryParse(Console.ReadLine(), out int y);
                //check for the out bounds and empty !
                if (x > 3 || y > 3 || x < 1 || y < 1 || board[x - 1, y - 1] != '.')
                {
                    Console.WriteLine("Invalid move! Pick an empty cell using 1 to 3."); //this is for the edge case 
                    continue;
                }
                //now try to have the values over there that i think (x.y_ should be there --> input it !
                board[x - 1, y - 1] = moves1;

                //this is getting the valye will be chnages!
                moves++;//update it 
                bool win = (board[0, 0] == moves1 && board[1, 1] == moves1 && board[2, 2] == moves1) ||
                     (board[2, 0] == moves1 && board[1, 1] == moves1 && board[0, 2] == moves1);
                for (int i = 0; i < 3; i++)
                    if ((board[i, 0] == moves1 && board[i, 1] == moves1 && board[i, 2] == moves1) ||
                        (board[0, i] == moves1 && board[1, i] == moves1 && board[2, i] == moves1))
                        win = true;
                if (win)
                {
                    for (int k = 0; k < 3; k++)
                        Console.WriteLine(board[0, k] + " " + board[1, k] + " " + board[2, k]);
                    Console.WriteLine(moves1 + " wins!");
                    return;
                }

                moves1 = moves1 == 'X' ? 'O' : 'X';
            }

            Console.WriteLine("Draw!");
        }

        public void playRockPaperScissors()
        {
            string[] choices = { "rock", "paper", "scissors" };
            Random random = new Random();
            string computerChoice = choices[random.Next(choices.Length)];
            Console.WriteLine("Welcome to Rock, Paper, Scissors!");
            Console.Write("Enter your choice (rock, paper, scissors): ");
            string userChoice = Console.ReadLine()?.ToLower();
            if (Array.Exists(choices, choice => choice == userChoice))
            {
                Console.WriteLine($"Computer chose: {computerChoice}");
                if (userChoice == computerChoice)
                {
                    Console.WriteLine("It's a tie!");
                }
                else if ((userChoice == "rock" && computerChoice == "scissors") ||
                         (userChoice == "paper" && computerChoice == "rock") ||
                         (userChoice == "scissors" && computerChoice == "paper"))
                {
                    Console.WriteLine("You win!");
                }
                else
                {
                    Console.WriteLine("Computer wins!");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Please choose rock, paper, or scissors.");
            }
        }

        public void readURL(string url) // this part is not cleared to me and i have taken help!
        {
            try
            {
                if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
                    !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Please enter a valid HTTP or HTTPS URL!");
                    return;
                }

                Console.WriteLine("Fetching webpage...");
                Console.WriteLine("----------------------------------------");

                using Cosmos.Network.Http.HttpClient client =
                    new Cosmos.Network.Http.HttpClient
                    {
                        Timeout = TimeSpan.FromSeconds(30)
                    };

                using Cosmos.Network.Http.HttpResponseMessage response =
                    client.Get(url);

                Console.WriteLine("HTTP Status: " + (int)response.StatusCode);

                string html = response.Content.ReadAsString();

                html = System.Text.RegularExpressions.Regex.Replace(
                    html,
                    @"(?is)<(script|style)\b.*?</\1>",
                    " "
                );

                html = System.Text.RegularExpressions.Regex.Replace(
                    html,
                    @"<[^>]+>",
                    "\n"
                );

                html = html.Replace("&amp;", "&")
                           .Replace("&nbsp;", " ")
                           .Replace("&quot;", "\"")
                           .Replace("&#39;", "'")
                           .Replace("&lt;", "<")
                           .Replace("&gt;", ">");

                html = System.Text.RegularExpressions.Regex.Replace(
                    html,
                    @"[ \t]+",
                    " "
                );

                html = System.Text.RegularExpressions.Regex.Replace(
                    html,
                    @"\n\s*\n+",
                    "\n"
                );

                Console.WriteLine();
                Console.WriteLine("WEBPAGE CONTENT");
                Console.WriteLine("----------------------------------------");

                Pager.Show(html.Trim());

                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Finished reading webpage!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("URL Error: " + ex.Message);
            }
        }


        public void connectN()
        {
            Console.WriteLine("Connecting to the network...");
            //The logic of my code is going here!

            //if the count of the devic is 0 then NO net

            if (NetworkManager.DeviceCount == 0)
            {
                Console.WriteLine("No network devices found! so you will not be able to connect !");
                return;
            }

            //display the device name 
            Console.WriteLine("Network devices found: " + NetworkManager.DeviceCount);

            DhcpClient dhcpClient = new DhcpClient(); //getting the dhcp to connect to the net !

            //display the edge!
            int result = dhcpClient.SendDiscoverPacket();

            if (result != -1)
            {
                Console.WriteLine("Dhcp is sucessfully connected to the network!");

                Console.WriteLine(
                    "IP Address: " +
                    NetworkManager.Primary.IPConfig?.Address.ToString() //W should be there my bad i used the largeer case over hewe
                );
            }
            else
            {
                Console.WriteLine("Dhcp is not connected to the network! LOL no network available~``` ");
            }
        }

        public void searchWeb(string query)
        {
            try
            {
                Console.WriteLine("Searching the web for: " + query);
                Console.WriteLine("----------------------------------------");

                string url = "https://html.duckduckgo.com/html/?q=" +
                             Uri.EscapeDataString(query);

                using Cosmos.Network.Http.HttpClient client = new Cosmos.Network.Http.HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(30)
                };

                using Cosmos.Network.Http.HttpResponseMessage response = client.Get(url);

                Console.WriteLine("HTTP Status: " + (int)response.StatusCode);

                string html = response.Content.ReadAsString();

                int position = 0;
                int count = 0;

                while (count < 5)
                {
                    position = html.IndexOf(
                        "class=\"result__a\"",
                        position,
                        StringComparison.OrdinalIgnoreCase
                    );

                    if (position == -1)
                        break;

                    int hrefStart = html.IndexOf("href=\"", position);

                    if (hrefStart == -1)
                        break;

                    hrefStart += 6;

                    int hrefEnd = html.IndexOf("\"", hrefStart);

                    if (hrefEnd == -1)
                        break;

                    string link = html.Substring(hrefStart, hrefEnd - hrefStart);

                    int titleStart = html.IndexOf(">", hrefEnd) + 1;
                    int titleEnd = html.IndexOf("</a>", titleStart);

                    if (titleEnd == -1)
                        break;

                    string title = html.Substring(
                        titleStart,
                        titleEnd - titleStart
                    );

                    title = System.Text.RegularExpressions.Regex.Replace(
                        title, "<.*?>", ""
                    );

                    title = title.Replace("&amp;", "&")
                                 .Replace("&quot;", "\"")
                                 .Replace("&#x27;", "'");

                    int uddg = link.IndexOf("uddg=", StringComparison.OrdinalIgnoreCase);

                    if (uddg != -1)
                    {
                        string encodedLink = link.Substring(uddg + 5);
                        int end = encodedLink.IndexOf("&");

                        if (end != -1)
                            encodedLink = encodedLink.Substring(0, end);

                        link = Uri.UnescapeDataString(encodedLink);
                    }

                    if (!string.IsNullOrWhiteSpace(title))
                    {
                        count++;

                        Console.WriteLine();
                        Console.WriteLine(count + ". " + title);
                        Console.WriteLine(link);
                        Console.WriteLine("----------------------------------------");
                    }

                    position = titleEnd + 4;
                }

                if (count == 0)
                {
                    Console.WriteLine("No results found.");
                    Console.WriteLine("The search provider may have blocked the request.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Search error: " + ex.Message);
            }
        }
      

        protected override void BeforeRun()
        {
            fileSystem();

            bootTime = DateTime.Now;

            Console.Clear();
            Console.WriteLine("------------------------------------Praxy0S------------------------------------------");
            Console.WriteLine("Booting OS...");
            Console.WriteLine("--------------------------------------------------------------------------------------");
        }
       

        List<string> history = new List<string>();

        protected override void Run()
        {
            Console.Write(":)->-<(: ");

            string input = Console.ReadLine() ?? "";

            history.Add(input); //addind them in the history list!

            if (input.Equals("help", StringComparison.OrdinalIgnoreCase))
            {
                // this is the place the users would get the help to how to use this system!
                // this is the version of it !
                Console.WriteLine("Welcome to this help section!");
                Console.WriteLine("Commands till now:");
                Console.WriteLine("About-> Shows the version and the direction of this project!");
                Console.WriteLine("Contact-> Shows my actual Email Address that you can use to contact me !");
                Console.WriteLine("Clear-> Which clears the screen!");
                Console.WriteLine("Version-> shows the version of this OS");
                Console.WriteLine("Exit->Stops the Entire OS and shuts it down!");
                Console.WriteLine("echo-> function to print the vals");
                Console.WriteLine("Date->shows the date ");
                Console.WriteLine("Calc-> Helps to do +,-,*,/ operations in this !");
                Console.WriteLine("History->Shows the history of the commands you have entered!");
                Console.WriteLine("UpTime->Tells us the amount of the time the OS running since it is booted!");
                Console.WriteLine("Sysinfo->Shows the system information!");
                Console.WriteLine("mkdir->adds the file in your system!");
                Console.WriteLine("ClearHistory->Clears the history of the commands you have entered!");
                Console.WriteLine("NumberGuessingGame->Starts the number guessing game!");
                Console.WriteLine("playRockPaperScissors->Starts the rock paper scissors game!");
                Console.WriteLine("connectN->Connects to a network!");
                Console.WriteLine("searchWeb <query>->Searches the web for the query you have entered!");
                Console.WriteLine("readURL <URL>->Fetches and displays webpage text!");
                Console.WriteLine("ai->starts the AI chatBot that will help you to answer your queries!");
                Console.WriteLine("coinToss->starts the coin toss game!");
                Console.WriteLine("quiz->starts the quiz game!");
                Console.WriteLine("tic-tac-toe->starts the tic-tac-toe game!");
                Console.WriteLine("gui->starts the graphical user interface!");
                Console.WriteLine("catchBox->starts the catch a box game!");
                Console.WriteLine("RPS->starts the rock paper scissors game but it is in GUI!");
                Console.WriteLine("treasure->starts the treasure hunt game!");
                Console.WriteLine("diceGUI->starts the dice roll game in GUI");
                Console.WriteLine("snake->play the iconic snake game in my OS");
                Console.WriteLine("Notepad->Adding a notepad over here");
                Console.WriteLine("Prax->to start the Prax Programming Language and do something with it !");
                Console.WriteLine("PraxPet->a pet that lives and you have to take care of it !");
                Console.WriteLine("life->the game of life simulation!");
                Console.WriteLine("matrix->escape the matrix :) for that run this command!");
                Console.WriteLine("audio->to add the audio feature in it ! :)");
                Console.WriteLine("piano->to play the piano :)");
                Console.WriteLine("Doom->to play the iconic game DOOM !");
                Console.WriteLine("seeStatusOFMouse->so it is right now a driver class i am learning and trying to do it on laptop :)");
                Console.WriteLine("weather->to access the weather shit :)");
            }
            else if (input.Equals("About", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("PraxyOS v11.45");
                Console.WriteLine("This is a student lead project to understand the ways our system interacts with others!");
                Console.WriteLine("It is a passion project for me and I hope I can make something out of it :)");
            }
            else if (input.Equals("Contact", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Contact Me");
                Console.WriteLine("palprabuddhaofficial@gmail.com");
                Console.WriteLine("No spam please 😢");
            }
            else if (input.Equals("Clear", StringComparison.OrdinalIgnoreCase))
            {
                Console.Clear(); //helps to clear the screen window for us !
            }
            else if (input.Equals("Version", StringComparison.OrdinalIgnoreCase))
            {
                const string version = "v11.45";
                Console.WriteLine("The current version is " + version);
            }
            else if (input.Equals("Exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("-----------System closing--------");
                Sys.Power.Shutdown();
            }
            else if (input.StartsWith("echo ", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The output will be :" + input.Substring(5).Trim());
            }
            else if (input.Equals("date", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Current Date: " + DateTime.Now.ToString("dd-MM-yyyy"));
                Console.WriteLine("Current Time: " + DateTime.Now.ToString("HH:mm:ss"));
            }
            else if (input.StartsWith("Calc", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = input.Split(
                    new char[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                if (parts.Length != 3 ||
                    !int.TryParse(parts[1], out int num1) ||
                    !int.TryParse(parts[2], out int num2))
                {
                    Console.WriteLine("Usage: calc <number> <number>, then press + - * /");
                }
                else
                {
                    Console.Write("Operator (+ - * /): ");
                    char choice = Console.ReadKey().KeyChar;
                    Console.WriteLine();

                    float result = 0f;
                    bool ok = true;

                    switch (choice)
                    {
                        case '+':
                            result = (float)num1 + num2;
                            break;

                        case '-':
                            result = (float)num1 - num2;
                            break;

                        case '*':
                            result = (float)num1 * num2;
                            break;

                        case '/':
                            if (num2 == 0)
                            {
                                Console.WriteLine("Cannot divide by 0!");
                                ok = false;
                            }
                            else
                            {
                                result = (float)num1 / num2;
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid operator!");
                            ok = false;
                            break;
                    }

                    if (ok)
                    {
                        Console.WriteLine("The result is " + result);
                    }
                }
            }
            else if (input.Equals("Sysinfo", StringComparison.OrdinalIgnoreCase))
            {
                ShowSysInfo();
            }
            else if (input.Equals("History", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The History of the commands you typed!:)");

                for (int i = 0; i < history.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + history[i] + "\n");
                    //shows the input and it has been added to the 'history' list!
                }
            }
            else if (input.Equals("UpTime", StringComparison.OrdinalIgnoreCase))
            {
                //assume it the time be 0:00:00 and then booted then use the c# help to add the time !
                //UpTime=current-elapsed time !

                DateTime currentTime = DateTime.Now;
                TimeSpan uptime = currentTime - bootTime;

                Console.WriteLine("------------------------------------------");
                Console.WriteLine("           PRAXYOS SYSTEM UPTIME");
                Console.WriteLine("------------------------------------------");

                Console.WriteLine("Boot Time   : " + bootTime.ToString("HH:mm:ss"));
                Console.WriteLine("Current Time: " + currentTime.ToString("HH:mm:ss"));
                Console.WriteLine("Uptime      : " + uptime.ToString(@"dd\.hh\:mm\:ss"));

                Console.WriteLine("------------------------------------------");
            }
            else if (input.Equals("mkdir", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Usage: mkdir <directory_name>");
            }
            else if (input.StartsWith("mkdir ", StringComparison.OrdinalIgnoreCase))
            {
                string directoryName = input.Substring(6).Trim();

                if (string.IsNullOrWhiteSpace(directoryName))
                {
                    Console.WriteLine("Error: Directory name cannot be empty!");
                }
                else if (!fileSystemReady)
                {
                    Console.WriteLine("Filesystem is not mounted!");
                    Console.WriteLine("Cannot create directories right now.");
                }
                else if (directoryName.Equals("mkdir", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("You cannot use a command name as a directory name!");
                }
                else if (directoryName.Equals("srija", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("YOU CAN'T NAME THIS AS SHE IS MY GF!");
                }
                else if (directoryName == "." || directoryName == ".." ||
                         directoryName.Contains("/") || directoryName.Contains("\\"))
                {
                    Console.WriteLine("Invalid directory name!");
                }
                else
                {
                    try
                    {
                        string path = "/mnt/" + directoryName;

                        Console.WriteLine("Directory name: " + directoryName);

                        if (Directory.Exists(path))
                        {
                            Console.WriteLine("Directory already exists!");
                        }
                        else
                        {
                            Directory.CreateDirectory(path);
                            Console.WriteLine("Directory created successfully!");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Filesystem error: " + ex.Message);
                    }
                }
            }
            else if (input.Equals("NumberGuessingGame", StringComparison.OrdinalIgnoreCase))
            {
                numberGuessingGame();
            }
            else if (input.Equals("ClearHistory", StringComparison.OrdinalIgnoreCase))
            {
                ClearHistory();
            }
            else if (input.Equals("playRockPaperScissors", StringComparison.OrdinalIgnoreCase))
            {
                playRockPaperScissors();
            }
            else if (input.Equals("connectN", StringComparison.OrdinalIgnoreCase))
            {
                connectN();
            }
            else if (input.Equals("searchWeb", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Usage: searchWeb <query>");
            }
            else if (input.StartsWith("searchWeb ", StringComparison.OrdinalIgnoreCase))
            {
                string query = input.Substring(10).Trim();

                if (string.IsNullOrWhiteSpace(query))
                {
                    Console.WriteLine("Error: Search query cannot be empty!");
                }
                else
                {
                    searchWeb(query);
                }
            }

            else if (input.Equals("readURL", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Usage: readURL <URL>");
            }
            else if (input.StartsWith("readURL ", StringComparison.OrdinalIgnoreCase))
            {
                string url = input.Substring(8).Trim();

                if (string.IsNullOrWhiteSpace(url))
                {
                    Console.WriteLine("URL cannot be empty!");
                }
                else
                {
                    readURL(url);
                }
            }
            else if (input.StartsWith("ai ", StringComparison.OrdinalIgnoreCase))
            {
                string question = input.Substring(3).Trim();

                if (string.IsNullOrWhiteSpace(question))
                {
                    Console.WriteLine("Please enter a question!");
                }
                else
                {
                    PraxyAI.Ask(question);
                }
            }
            else if(input.Equals("coinToss", StringComparison.OrdinalIgnoreCase))
            {
                cointToss();
            }
            else if (input.Equals("quiz", StringComparison.OrdinalIgnoreCase))
            {
                playQuiz();
            }
            else if(input.Equals("tic-tac-toe", StringComparison.OrdinalIgnoreCase))
            {
                playTicTacToe();
            }
            else if(input.Equals("catchBox", StringComparison.OrdinalIgnoreCase))
            {
                CatchBox.Show();
            }
            else if(input.Equals("RPS", StringComparison.OrdinalIgnoreCase))
            {
                RPS.Show();
            }
            else if(input.Equals("treasure", StringComparison.OrdinalIgnoreCase))
            {
                Treasure.Show();
            }
            else if(input.Equals("diceGUI", StringComparison.OrdinalIgnoreCase))
            {
                DiceRoll.Show();
            }
            else if(input.Equals("snake", StringComparison.OrdinalIgnoreCase))
            {
             // SnakeGame.show();
            }
            else if(input.Equals("Notepad", StringComparison.OrdinalIgnoreCase))
            {
                Notepad.Show();
            }
            else if (input.Equals("Prax", StringComparison.OrdinalIgnoreCase))
            {
                Cool.Start();
            }
            else if (input.Equals("GUI", StringComparison.OrdinalIgnoreCase))
            {
                Gui.Show();
            }
           /* else if (input.Equals("PraxPet",StringComparison.OrdinalIgnoreCase))
            {
                PraxyPet.StartPet(TerminalWriteLine, ReadTerminalInput, fileSystemReady);
            }*/
            else if (input.Equals("life", StringComparison.OrdinalIgnoreCase))
            {
                PraxyArt.Life();
            }

            else if (input.Equals("matrix", StringComparison.OrdinalIgnoreCase))
            {
                PraxyArt.Matrix();
            }
            else if (input.Equals("audio", StringComparison.OrdinalIgnoreCase))
            {
                AudioCommands.AudioCommand(input); //lets see it first
            }
            else if (input.Equals("piano", StringComparison.OrdinalIgnoreCase))
            {
                Piano.Show();
            }
            else if (input.Equals("doom",StringComparison.OrdinalIgnoreCase))
            {
                Doom.Show();
            }
            else if (input.Equals("seeStatusOFMouse",StringComparison.OrdinalIgnoreCase))
            {
                //HERE the code calls!
                Driver.show();


            }
            else if (input.Equals("weather",StringComparison.OrdinalIgnoreCase))
            {
                weather.Show();
            }
            else
            {
                Console.WriteLine("Unknown Command!");
            }
        }

        private void TerminalWriteLine(string obj)
        {
            throw new NotImplementedException();
        }

        private string ReadTerminalInput(string arg)
        {
            throw new NotImplementedException();
        }
    }
}
