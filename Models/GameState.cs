namespace WordleMcpServer.Models;

/// <summary>
/// Represents the current state of a Wordle game
/// </summary>
public class GameState
{
    public string TargetWord { get; set; } = string.Empty;
    public List<GuessResult> Guesses { get; set; } = new();
    public bool IsComplete { get; set; }
    public bool IsWon { get; set; }
    public int MaxGuesses { get; set; } = 6;
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    
    public int RemainingGuesses => MaxGuesses - Guesses.Count;
    public bool CanGuess => !IsComplete && RemainingGuesses > 0;
}
