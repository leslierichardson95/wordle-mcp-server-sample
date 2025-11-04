namespace WordleMcpServer.Models;

/// <summary>
/// Represents the result of a single letter guess
/// </summary>
public enum LetterResult
{
    /// <summary>Letter is not in the word</summary>
    NotInWord,
    
    /// <summary>Letter is in the word but wrong position</summary>
    WrongPosition,
    
    /// <summary>Letter is correct and in the right position</summary>
    Correct
}

/// <summary>
/// Represents the result of a complete guess
/// </summary>
public class GuessResult
{
    public string Word { get; set; } = string.Empty;
    public LetterResult[] Results { get; set; } = Array.Empty<LetterResult>();
    public bool IsCorrect => Results.All(r => r == LetterResult.Correct);
}
