<div align="center">
 
# 🖥️ PraxyOS
 
**A hobby OS with a terminal, a mouse-driven GUI, AI and its own tiny language.**
 
![C#](https://img.shields.io/badge/C%23-.NET-512BD4) ![Cosmos](https://img.shields.io/badge/built%20on-Cosmos-0A7E8C) ![QEMU](https://img.shields.io/badge/runs%20in-QEMU-FF6600)
 
[🌐 Website](https://praxy-os.vercel.app) · [🚀 Run it](#-run-it) · [⌨️ Commands](#️-commands)
 
![PraxyOS screenshot](screenshot.png)
 
</div>
 
## ✨ What's inside
 
| | |
|---|---|
| 💾 **Storage** | GPT partitioning, FAT32 formatting and mounting, folder creation |
| 🌐 **Network** | DHCP, web search, webpage reader with paging |
| 🤖 **AI** | Ask Gemini questions from the terminal |
| 🖱️ **GUI** | Mouse pointer, clickable menus and games |
| 🧪 **Prax** | A tiny interpreted language inside the OS |
| 🎮 **Games** | Catch the Box, Snake, Treasure Hunt, Dice Duel, Rock Paper Scissors and more |
 
## ⌨️ Commands
 
| Command | What it does |
|---|---|
| `help` | Lists everything |
| `gui` | Opens the graphical menu |
| `prax` | Starts the Prax language |
| `notepad`, `clock` | Notes and a digital clock |
| `connectN` | Connects to the network |
| `searchWeb <query>`, `readURL <url>` | Browse as text |
| `ai <question>` | Ask the AI |
| `mkdir <name>` | Creates a folder |
| `Sysinfo`, `date`, `UpTime`, `calc <a> <b>` | System tools |
| `Exit` | Shuts down |
 
## 🧪 A taste of Prax
 
```
let name = "Praxy"
print name
let x = 3
print 2+x*4
```
 
Output: `Praxy`, then `14`.
 
## 🚀 Run it
 
You need the .NET SDK, the Cosmos tools and QEMU.
 
```
git clone https://github.com/prabuddha34/Praxy-OS.git
cd Praxy-OS
cosmos build
cosmos run
```
 
- For `ai`, put your own [Gemini API key](https://aistudio.google.com/apikey) in `AI.cs`. **Never commit it.**
- Type `connectN` before using web or AI commands.
- Use a virtual machine only. On a blank disk PraxyOS creates and formats a partition.
 
## 🗺️ Roadmap
 
- `ls`, `cat` and saving files
- `if`, loops and `run file.prax` for Prax
- Proper windows in the GUI
 
## 🙏 Credits
 
Built by [Prabuddha Pal](https://github.com/prabuddha34) on the [Cosmos](https://github.com/CosmosOS/Cosmos) framework, with AI help for parts of the code and debugging.
 
