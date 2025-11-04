# Wordle MCP Server - Testing Guide

## Setup Instructions

### 1. Reload VS Code Window
After creating the MCP configuration, reload VS Code:
- Press `Ctrl+Shift+P` (or `Cmd+Shift+P` on Mac)
- Type "Developer: Reload Window"
- Press Enter

### 2. Enable MCP Server in Copilot
The Wordle MCP server should now be available in GitHub Copilot's agent mode.

## Testing the Server

### Step 1: Start a Game
Ask Copilot:
```
Start a new Wordle game
```

### Step 2: Make Guesses
Try guessing 5-letter words:
```
Make a guess: CRANE
```

### Step 3: Check Status
View your game progress:
```
Show my Wordle game status
```

### Step 4: Get Help
If you need the rules:
```
How do I play Wordle?
```

## Example Conversation

**You:** Start a new Wordle game

**Copilot:** ✅ Starting a new game...
(Game board shows empty slots)

**You:** Guess SLATE

**Copilot:** 📊 Processing your guess...
```
S 🟨  L ⬜  A 🟩  T ⬜  E 🟨
```
Good try! You have 5 guesses remaining.

**You:** Guess CRATE

**Copilot:** 🎉 Congratulations! You guessed the word 'CRATE' in 2 tries!

## Available Commands

The MCP server provides these tools to Copilot:
- **start_game** - Start a new Wordle game
- **make_guess** - Submit a 5-letter word guess
- **get_game_status** - View current game state
- **get_help** - Display game rules

## Troubleshooting

### Server not appearing in Copilot
1. Check that `.vscode/mcp.json` exists
2. Verify the file path in `mcp.json` is correct
3. Reload VS Code window
4. Check Copilot settings

### Build errors
Run in terminal:
```bash
dotnet build
```

### Test manually
Run the server directly:
```bash
dotnet run
```

The server should start and wait for MCP protocol messages via stdin/stdout.

## Tips for Playing

- Start with words that have common vowels: ADIEU, AUDIO, OUIJA
- Use words with common consonants: STERN, PLANT, BRICK
- Pay attention to yellow letters - they're in the word but wrong position
- Green letters are correct - keep them in the same position
- Gray letters are not in the word - avoid them

Good luck! 🍀
