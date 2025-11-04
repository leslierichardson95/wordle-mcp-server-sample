using WordleMcpServer.Models;

namespace WordleMcpServer.Services;

/// <summary>
/// Service for managing Wordle game logic
/// </summary>
public class WordleGameService
{
    private readonly WordListService _wordListService;
    private GameState? _currentGame;

    public WordleGameService(WordListService wordListService)
    {
        _wordListService = wordListService;
    }

    /// <summary>
    /// Starts a new game
    /// </summary>
    public GameState StartNewGame()
    {
        _currentGame = new GameState
        {
            TargetWord = _wordListService.GetRandomWord(),
            Guesses = new List<GuessResult>(),
            IsComplete = false,
            IsWon = false,
            MaxGuesses = 5,
            StartTime = DateTime.UtcNow
        };

        return _currentGame;
    }

    /// <summary>
    /// Makes a guess in the current game
    /// </summary>
    public (bool success, string message, GuessResult? result) MakeGuess(string word)
    {
        if (_currentGame == null)
        {
            return (false, "No active game. Please start a new game first.", null);
        }

        if (_currentGame.IsComplete)
        {
            return (false, "Game is already complete. Start a new game to play again.", null);
        }

        if (!_currentGame.CanGuess)
        {
            return (false, "No more guesses remaining.", null);
        }

        // Validate the word
        word = word.ToUpper().Trim();
        
        if (word.Length != 5)
        {
            return (false, "Word must be exactly 5 letters long.", null);
        }

        // Check if word contains only letters
        if (!word.All(char.IsLetter))
        {
            return (false, "Word must contain only letters.", null);
        }

        // Process the guess
        var result = EvaluateGuess(word, _currentGame.TargetWord);
        _currentGame.Guesses.Add(result);

        // Check if game is complete
        if (result.IsCorrect)
        {
            _currentGame.IsComplete = true;
            _currentGame.IsWon = true;
            return (true, $"🎉 Congratulations! You guessed the word '{_currentGame.TargetWord}' in {_currentGame.Guesses.Count} tries!", result);
        }

        if (_currentGame.RemainingGuesses == 0)
        {
            _currentGame.IsComplete = true;
            _currentGame.IsWon = false;
            return (true, $"😔 Game over! The word was '{_currentGame.TargetWord}'.", result);
        }

        return (true, $"Good try! You have {_currentGame.RemainingGuesses} guesses remaining.", result);
    }

    /// <summary>
    /// Evaluates a guess against the target word
    /// </summary>
    private GuessResult EvaluateGuess(string guess, string target)
    {
        var results = new LetterResult[5];
        var targetChars = target.ToCharArray();
        var guessChars = guess.ToCharArray();
        var used = new bool[5];

        // First pass: Mark correct letters (green)
        for (int i = 0; i < 5; i++)
        {
            if (guessChars[i] == targetChars[i])
            {
                results[i] = LetterResult.Correct;
                used[i] = true;
            }
        }

        // Second pass: Mark wrong position letters (yellow)
        for (int i = 0; i < 5; i++)
        {
            if (results[i] == LetterResult.Correct)
                continue;

            bool found = false;
            for (int j = 0; j < 5; j++)
            {
                if (!used[j] && guessChars[i] == targetChars[j])
                {
                    results[i] = LetterResult.WrongPosition;
                    used[j] = true;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                results[i] = LetterResult.NotInWord;
            }
        }

        return new GuessResult
        {
            Word = guess,
            Results = results
        };
    }

    /// <summary>
    /// Gets the current game state
    /// </summary>
    public GameState? GetCurrentGame()
    {
        return _currentGame;
    }

    /// <summary>
    /// Formats the game state as a readable string
    /// </summary>
    public string FormatGameState()
    {
        if (_currentGame == null)
        {
            return "No active game. Start a new game to play!";
        }

        var output = new System.Text.StringBuilder();
        output.AppendLine("=== Wordle Game Status ===");
        output.AppendLine();

        // Show guesses
        for (int i = 0; i < _currentGame.Guesses.Count; i++)
        {
            var guess = _currentGame.Guesses[i];
            output.Append($"Guess {i + 1}: ");
            
            for (int j = 0; j < 5; j++)
            {
                var letter = guess.Word[j];
                var emoji = guess.Results[j] switch
                {
                    LetterResult.Correct => "🟩",
                    LetterResult.WrongPosition => "🟨",
                    _ => "⬜"
                };
                output.Append($"{emoji} ");
            }
            output.AppendLine($"  ({guess.Word})");
        }

        // Show remaining slots
        for (int i = _currentGame.Guesses.Count; i < _currentGame.MaxGuesses; i++)
        {
            output.AppendLine($"Guess {i + 1}: ⬛ ⬛ ⬛ ⬛ ⬛");
        }

        output.AppendLine();
        output.AppendLine($"Guesses used: {_currentGame.Guesses.Count}/{_currentGame.MaxGuesses}");
        output.AppendLine($"Remaining: {_currentGame.RemainingGuesses}");
        
        if (_currentGame.IsComplete)
        {
            if (_currentGame.IsWon)
            {
                output.AppendLine($"✅ Status: WON! The word was '{_currentGame.TargetWord}'");
            }
            else
            {
                output.AppendLine($"❌ Status: LOST. The word was '{_currentGame.TargetWord}'");
            }
        }
        else
        {
            output.AppendLine("⏳ Status: In Progress");
        }

        return output.ToString();
    }
}
