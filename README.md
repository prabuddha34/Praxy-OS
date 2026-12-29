<div align="center">

# 🖥️ PraxyOS

**A hobby OS in C# with a terminal, a mouse GUI, AI, sound and its own tiny language.**

[🌐 Website](https://praxy-os.vercel.app) · [🚀 Run it](#-run-it)

![PraxyOS screenshot](screenshot.png)

</div>

Built on the [Cosmos](https://github.com/CosmosOS/Cosmos) framework and run in QEMU, as a student project to learn how an OS works.

## 🧰 System

| Command | What it does |
|---|---|
| `help` | Lists the commands |
| `About`, `Version`, `Sysinfo`, `Contact` | Information about the OS |
| `date`, `UpTime` | Date, time and time since boot |
| `echo <text>` | Prints your text |
| `calc <a> <b>` | Then press `+ - * /` (whole numbers) |
| `History`, `ClearHistory` | Show or clear command history |
| `Clear`, `Exit` | Clear the screen, shut down |

## 💾 Storage

GPT partitioning and FAT32 formatting and mounting. `mkdir <name>` creates a folder.

## 🌐 Network and AI

| Command | What it does |
|---|---|
| `connectN` | Connects using DHCP |
| `searchWeb <query>` | Searches the web |
| `readURL <url>` | Reads a webpage as text, page by page |
| `ai <question>` | Asks Gemini (needs your API key) |

## 🖱️ GUI, apps and sound

| Command | What it does |
|---|---|
| `GUI` | Mouse-driven graphical menu |
| `Notepad` | Notepad app |
| `piano` | One-octave piano you play with the mouse |
| `audio` | Audio commands |
| `life`, `matrix` | Visual effects |

## 🎮 Games

| Command | Game |
|---|---|
| `catchBox` | Catch the Box (mouse) |
| `treasure` | Treasure Hunt (mouse) |
| `diceGUI` | Dice Duel (mouse) |
| `RPS` | Rock Paper Scissors (GUI) |
| `playRockPaperScissors` | Rock Paper Scissors (text) |
| `tic-tac-toe` | Two-player Tic-Tac-Toe |
| `NumberGuessingGame`, `coinToss`, `quiz` | Text games |

## 🧪 Prax, the built-in language

Type `Prax` to start and `exit` to leave.

```
let name = "Praxy"
print name
type name
len name
let x = 3
print 2+x*4
say hello from Prax
```

## 🚀 Run it

You need the .NET SDK, the Cosmos tools and QEMU.

```
git clone https://github.com/prabuddha34/Praxy-OS.git
cd Praxy-OS
cosmos build
cosmos run --audio intel-hda
```

- The `--audio` option adds a sound card, needed for the piano.
- Type `connectN` before using web or AI commands.
- For `ai`, put your own [Gemini API key](https://aistudio.google.com/apikey) in `AI.cs`. **Never commit it.**
- Use a virtual machine only. On a blank disk PraxyOS creates and formats a partition.

## 🗺️ Roadmap

- `ls`, `cat` and file writing
- `if`, loops and script files for Prax
- Snake

## 🙏 Credits

Built by [Prabuddha Pal](https://github.com/prabuddha34), with AI help for parts of the code and debugging.
