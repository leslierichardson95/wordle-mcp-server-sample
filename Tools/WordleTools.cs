using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using WordleMcpServer.Services;

namespace WordleMcpServer.Tools;

/// <summary>
/// MCP tools for the Wordle game
/// </summary>
[McpServerToolType]
public static class WordleTools
{
    [McpServerTool]
    [Description("Starts a new Wordle game. Returns the game status.")]
    public static string StartGame(WordleGameService gameService)
    {
        var game = gameService.StartNewGame();
        return JsonSerializer.Serialize(new
        {
            message = "🎮 New Wordle game started! Try to guess the 5-letter word in 5 attempts.",
            status = gameService.FormatGameState()
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    [McpServerTool]
    [Description("Makes a guess in the current Wordle game. Requires a 5-letter word.")]
    public static string MakeGuess(
        WordleGameService gameService,
        [Description("A 5-letter word to guess")] string word)
    {
        var (success, message, result) = gameService.MakeGuess(word);

        if (!success)
        {
            return JsonSerializer.Serialize(new
            {
                success = false,
                message = message
            }, new JsonSerializerOptions { WriteIndented = true });
        }

        return JsonSerializer.Serialize(new
        {
            success = true,
            message = message,
            guess = result!.Word,
            feedback = FormatFeedback(result),
            status = gameService.FormatGameState()
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    [McpServerTool]
    [Description("Gets the current game status, including all guesses and remaining attempts.")]
    public static string GetGameStatus(WordleGameService gameService)
    {
        var game = gameService.GetCurrentGame();
        
        if (game == null)
        {
            return JsonSerializer.Serialize(new
            {
                message = "No active game. Use 'start_game' to begin a new game."
            }, new JsonSerializerOptions { WriteIndented = true });
        }

        return JsonSerializer.Serialize(new
        {
            status = gameService.FormatGameState(),
            guessesUsed = game.Guesses.Count,
            guessesRemaining = game.RemainingGuesses,
            isComplete = game.IsComplete,
            isWon = game.IsWon
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    [McpServerTool]
    [Description("Gets help and rules for playing Wordle.")]
    public static string GetHelp()
    {
        var helpText = @"
🎮 **Wordle Game Rules**

**Objective:**
Guess the secret 5-letter word in 5 attempts or less.

**How to Play:**
1. Start a new game using 'start_game'
2. Make guesses using 'make_guess' with a 5-letter word
3. After each guess, you'll receive color-coded feedback:
   - 🟩 Green: Letter is correct and in the right position
   - 🟨 Yellow: Letter is in the word but in the wrong position
   - ⬜ Gray: Letter is not in the word at all

**Available Commands:**
- start_game: Start a new Wordle game
- make_guess: Submit a 5-letter word guess
- get_game_status: View your current game progress
- get_help: Display these rules

**Tips:**
- Each guess must be a valid 5-letter word
- Use the feedback to narrow down the possibilities
- Common starting words: CRANE, SLATE, ADIEU, AUDIO

**Example:**
If you guess 'CRANE' and the word is 'CRATE':
C 🟩 R 🟩 A 🟩 N ⬜ E 🟨

This means: C, R, A are correct. N is not in the word. E is in the word but wrong position.

Good luck! 🍀
";

        return JsonSerializer.Serialize(new
        {
            help = helpText
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    private static string FormatFeedback(Models.GuessResult result)
    {
        var feedback = new System.Text.StringBuilder();
        
        for (int i = 0; i < 5; i++)
        {
            var letter = result.Word[i];
            var emoji = result.Results[i] switch
            {
                Models.LetterResult.Correct => "🟩",
                Models.LetterResult.WrongPosition => "🟨",
                _ => "⬜"
            };
            feedback.Append($"{letter} {emoji}  ");
        }

        return feedback.ToString().Trim();
    }
}
