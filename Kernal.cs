
using System;
using System.IO;
using System.Collections.Generic;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Fat;
using Cosmos.Kernel.System.Storage;
using Sys = Cosmos.Kernel.System;
using Cosmos.Kernel.System.Network;
using Cosmos.Network.Http;
using System.Text;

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

        public void ClearHistory()
        {
            history.Clear();
            Console.WriteLine("Command history cleared.");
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
                //Console.WriteLine("Contact-> Shows my actual Email Address that you can use to contact me !");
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
            else
            {
                Console.WriteLine("Unknown Command!");
            }
        }
    }
}
