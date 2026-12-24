# PraxyOS 🖥️

A command-line hobby operating system written in C# on the [Cosmos](https://github.com/CosmosOS/Cosmos) framework. It's a student passion project to learn how an OS talks to disks, networks and users.

## Features

- FAT32 file system with directory creation
- DHCP networking
- Web search and a webpage text reader with paging
- AI assistant powered by the Google Gemini API
- Games: number guessing, rock paper scissors, coin toss, quiz and two-player Tic-Tac-Toe

## Commands

| Command | What it does |
|---|---|
| `help` | Lists the commands |
| `About`, `Version`, `Sysinfo` | Information about the OS |
| `Clear`, `Exit` | Clear the screen, shut down |
| `date`, `UpTime` | Current date and time, time since boot |
| `echo <text>` | Prints your text |
| `calc <a> <b>` | Then press `+ - * /` (whole numbers) |
| `History`, `ClearHistory` | Show or clear command history |
| `mkdir <name>` | Creates a folder |
| `connectN` | Connects to the network |
| `searchWeb <query>` | Searches the web |
| `readURL <url>` | Shows a webpage as text |
| `ai <question>` | Asks the AI |
| `NumberGuessingGame`, `playRockPaperScissors`, `coinToss`, `quiz`, `tic-tac-toe` | Games |

## Running it

You need the .NET SDK, the Cosmos tools and QEMU.

1. Clone the repo:
   ```
   git clone https://github.com/prabuddha34/Praxy-OS.git
   cd Praxy-OS
   ```
2. For the AI, create a key at [Google AI Studio](https://aistudio.google.com/apikey) and put it in `AI.cs` in place of `PUT_YOUR_KEY_HERE`. **Never commit your key.**
3. Build and run:
   ```
   cosmos build
   cosmos run
   ```
4. Inside PraxyOS, type `connectN` before using the web or AI commands.

> Run PraxyOS in a virtual machine. On a blank disk it creates a partition and formats it.

## Roadmap

- `ls`, `cat` and file writing
- Split the kernel into smaller files
- More games
