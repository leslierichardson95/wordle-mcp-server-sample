# Wordle MCP Server

A Model Context Protocol (MCP) server implementation that allows you to play Wordle through AI assistants like GitHub Copilot.

## 🎮 Features

- ✅ Start a new Wordle game with a random 5-letter word
- ✅ Make guesses and receive color-coded feedback
- ✅ View game status and progress
- ✅ Get game rules and help
- ✅ Play through natural language with GitHub Copilot

## 📋 Requirements

- .NET 9.0 SDK or later
- Visual Studio Code with GitHub Copilot
- MCP support enabled in VS Code

## 🚀 Quick Start

### 1. Clone and Build

```bash
cd wordle-mcp-server-sample
dotnet restore
dotnet build
```

### 2. Configure VS Code

The project includes `.vscode/mcp.json` configuration. To use it:

1. Open this project in VS Code
2. Reload the window (`Ctrl+Shift+P` → "Developer: Reload Window")
3. Open GitHub Copilot in agent mode
4. The Wordle server should now be available

### 3. Start Playing

Ask Copilot:
- "Start a new Wordle game"
- "Make a guess: CRANE"
- "Show my game status"
- "How do I play Wordle?"

### 4. Use MCP Prompts

The project includes pre-built prompts in the `.prompts/` directory:

```bash
.prompts/
├── prompts.json           # Structured MCP prompt definitions
└── wordle-prompts.md      # Comprehensive prompt templates
```

See [Wordle Prompts Guide](.prompts/wordle-prompts.md) for a complete list of useful prompts including:
- Basic gameplay prompts
- Strategic analysis prompts
- Pattern matching and word suggestions
- Learning and coaching prompts

## 🎯 Game Rules

- Guess the 5-letter word in 5 tries or less
- Each guess must be a valid 5-letter word
- After each guess, you'll receive feedback:
  - 🟩 **Green**: Letter is correct and in the right position
  - 🟨 **Yellow**: Letter is in the word but in the wrong position
  - ⬜ **Gray**: Letter is not in the word

## 🛠️ MCP Tools

This server provides the following tools to AI assistants:

| Tool | Description |
|------|-------------|
| `start_game` | Start a new Wordle game |
| `make_guess` | Submit a 5-letter word guess |
| `get_game_status` | View current game state and guesses |
| `get_help` | Display game rules and instructions |

## 💬 MCP Prompts

The server exposes 10 discoverable prompts via the MCP Prompts API:

| Prompt | Parameters | Description |
|--------|-----------|-------------|
| `quick_play` | - | Start and play with strategic guidance |
| `strategic_help` | guessesUsed, knownInfo, eliminatedLetters | Get strategic advice for current game |
| `pattern_match` | pattern | Find words matching a pattern like "_ _ E A D" |
| `suggest_starting_word` | - | Get starting word recommendations |
| `analyze_board` | - | Analyze current game state |
| `explain_strategy` | - | Learn optimal Wordle strategy |
| `letter_frequency` | - | Understand letter frequency analysis |
| `guided_play` | - | Step-by-step coaching through a game |
| `wordle_rules` | - | Learn the rules and how to play |
| `elimination_strategy` | eliminatedLetters | Get help with letter elimination |

See [How to Use Prompts](.prompts/HOW_TO_USE_PROMPTS.md) for details on accessing and using prompts.

## 📁 Project Structure

```
wordle-mcp-server-sample/
├── .github/
│   └── copilot-instructions.md  # Project tracking
├── .prompts/
│   ├── prompts.json             # MCP prompt definitions
│   ├── wordle-prompts.md        # Prompt templates & examples
│   └── HOW_TO_USE_PROMPTS.md    # Guide for using prompts
├── .vscode/
│   ├── mcp.json                 # MCP server configuration
│   └── tasks.json               # Build tasks
├── Models/
│   ├── GameState.cs             # Game state model
│   └── GuessResult.cs           # Guess result model
├── Prompts/
│   └── WordlePrompts.cs         # MCP prompt implementations
├── Services/
│   ├── WordListService.cs       # 400+ valid words
│   └── WordleGameService.cs     # Game logic
├── Tools/
│   └── WordleTools.cs           # MCP tool definitions
├── Program.cs                   # MCP server entry point
├── README.md                    # This file
└── TESTING.md                   # Testing guide
```

## 🧪 Testing

See [TESTING.md](TESTING.md) for detailed testing instructions.

### Manual Testing

Run the server directly:

```bash
dotnet run
```

The server communicates via stdin/stdout using the MCP protocol.

### Build and Run Tasks

- **Build**: `Ctrl+Shift+B` (or `Cmd+Shift+B` on Mac)
- **Run**: `Ctrl+Shift+P` → "Tasks: Run Task" → "run"

## 📝 Example Game

```
You: Start a new Wordle game

Copilot: 🎮 New game started!
Guess 1: ⬛ ⬛ ⬛ ⬛ ⬛
Guess 2: ⬛ ⬛ ⬛ ⬛ ⬛
...

You: Guess SLATE

Copilot: S 🟨  L ⬜  A 🟩  T ⬜  E 🟨
Good try! 5 guesses remaining.

You: Guess CRAVE

Copilot: C 🟩  R 🟩  A 🟩  V ⬜  E 🟨

You: Guess CRATE

Copilot: 🎉 Congratulations! You guessed 'CRATE' in 3 tries!
```

## 🏗️ Implementation Details

- **Framework**: .NET 9.0 Console Application
- **MCP SDK**: ModelContextProtocol v0.4.0-preview.3
- **Hosting**: Microsoft.Extensions.Hosting v9.0.10
- **Transport**: Standard I/O (stdin/stdout)
- **Word List**: 400+ common 5-letter words

## 📚 Learn More

- [Model Context Protocol Documentation](https://modelcontextprotocol.io/)
- [C# MCP SDK](https://github.com/modelcontextprotocol/csharp-sdk)
- [VS Code MCP Support](https://code.visualstudio.com/docs/copilot/customization/mcp-servers)

## 📄 License

MIT License

---

Made with ❤️ using the Model Context Protocol
