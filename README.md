# PraxyOS

<p align="center">
  <b>A hobby operating system built from scratch using C# and Cosmos.</b>
  <br>
  Exploring operating system concepts, low-level development, storage management, and system interaction.
</p>

---

## About

PraxyOS is an experimental operating system developed as a personal learning project using C# and the Cosmos operating system development framework.

The goal of this project is to understand how operating systems work internally while gradually building a functional command-line environment with features such as command execution, system information, uptime tracking, and filesystem operations.

This project is continuously evolving, with new functionality being added as development progresses.

## Current Version

**v11.45**

## Features

### Command-Line Interface
- Custom command-line shell.
- Interactive command input.
- Command history tracking.
- Case-insensitive command recognition.
- Custom terminal prompt: `:)->-<(:`

### System Commands

| Command | Description |
|---|---|
| `help` | Displays available commands. |
| `About` | Displays information about PraxyOS. |
| `Contact` | Displays developer contact information. |
| `Clear` | Clears the terminal screen. |
| `Version` | Displays the current OS version. |
| `Exit` | Shuts down the operating system. |
| `echo <text>` | Prints the supplied text. |
| `date` | Displays the current date and time. |
| `Calc <a> <b>` | Performs basic arithmetic operations. |
| `Sysinfo` | Displays system information. |
| `History` | Displays previously entered commands. |
| `UpTime` | Displays the system uptime. |
| `mkdir <name>` | Creates a directory on the mounted filesystem. |

### System Information
PraxyOS includes a custom system information screen displaying:
- Operating system name and version.
- Current operating status.
- Programming language.
- Development framework.
- Architecture information.

### Storage and Filesystem
- Virtual disk detection.
- GPT partition table initialization for a new blank disk.
- Partition creation.
- FAT32 filesystem formatting.
- Filesystem mounting at `/mnt`.
- Directory creation through the shell.
- Persistent virtual disk storage.

## Tech Stack

| Component | Technology |
|---|---|
| Programming Language | C# |
| OS Development Framework | Cosmos |
| Architecture Target | x86-64 |
| Filesystem | FAT32 |
| Partitioning | GPT |
| Virtualization | QEMU |
| Development Environment | Visual Studio / Cosmos SDK |

## Project Structure

```text
PraxyOS/
│
├── Kernel.cs
├── Project1.csproj
├── disk.img
│
└── output-x64/
    └── Project1.iso
```

## Getting Started

### Prerequisites

- Windows
- .NET SDK compatible with your Cosmos installation
- Cosmos Gen3 SDK
- QEMU
- PowerShell

### Build

Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/PraxyOS.git
```

Navigate to the project directory:

```powershell
cd Project1
```

Build the operating system:

```powershell
cosmos build -a x64
```

### Create a Virtual Disk

Create a 128 MB virtual disk:

```powershell
qemu-img create -f raw disk.img 128M
```

### Run

Launch PraxyOS using QEMU:

```powershell
cosmos run --disk disk.img
```

**Note:** The first boot initializes the blank virtual disk, creates a partition, and formats it as FAT32. Subsequent boots reuse the existing filesystem.

Only use a disposable virtual disk when testing automatic partitioning and formatting.

## Development Goals

PraxyOS is an ongoing project. Planned improvements include:

- [ ] Improved command-line interface.
- [ ] File creation and reading commands.
- [ ] Directory listing (`ls`).
- [ ] File deletion.
- [ ] Better filesystem navigation.
- [ ] More detailed system diagnostics.
- [ ] Improved error handling.
- [ ] Process and memory management experiments.
- [ ] More advanced operating system functionality.

## Philosophy

PraxyOS is not intended to compete with production operating systems.

It is a hands-on experiment in understanding how software interacts with hardware, how filesystems operate, and how an operating system can be built incrementally.

Every feature is an opportunity to learn something new.

## Developer

**Prabuddha Pal**

- GitHub: [@prabuddha34](https://github.com/prabuddha34)

---

<p align="center">
  <b>PraxyOS — Built with curiosity. Developed with passion.</b>
</p>
