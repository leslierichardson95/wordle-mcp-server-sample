using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace WordleMcpServer.Prompts;

/// <summary>
/// Contains MCP prompts for the Wordle game that can be discovered and used by AI assistants
/// </summary>
[McpServerPromptType]
public static class WordlePrompts
{
    [McpServerPrompt(Name = "quick_play"), Description("Start and play a quick round of Wordle with strategic guidance")]
    public static ChatMessage[] QuickPlayPrompt()
    {
        return
        [
            new(ChatRole.User, "Let's play a quick round of Wordle. Start a new game and suggest a good starting word."),
            new(ChatRole.Assistant, "I'll start a game and suggest strategy as we play.")
        ];
    }

    [McpServerPrompt(Name = "strategic_help"), Description("Get strategic advice for your current Wordle game")]
    public static string StrategyHelpPrompt(
        [Description("Number of guesses already used")] int guessesUsed,
        [Description("What you know (e.g., 'E in position 3, A in position 4')")] string knownInfo,
        [Description("Letters that aren't in the word")] string? eliminatedLetters = null)
    {
        var eliminated = string.IsNullOrWhiteSpace(eliminatedLetters) ? "none yet" : eliminatedLetters;
        return $"I have {guessesUsed} guesses used. Known: {knownInfo}. Eliminated letters: {eliminated}. What's the most strategic next guess?";
    }

    [McpServerPrompt(Name = "pattern_match"), Description("Find 5-letter words matching a specific pattern")]
    public static ChatMessage[] PatternMatchPrompt(
        [Description("Word pattern like '_ _ E A D' where underscore represents unknown letters")] string pattern)
    {
        return
        [
            new(ChatRole.User, $"Find 5-letter words that match the pattern: {pattern}"),
            new(ChatRole.Assistant, "I'll help you find words matching that pattern.")
        ];
    }

    [McpServerPrompt(Name = "explain_strategy"), Description("Learn about optimal Wordle strategy and gameplay")]
    public static ChatMessage[] ExplainStrategyPrompt()
    {
        return
        [
            new(ChatRole.User, "Explain Wordle strategy: why certain starting words are good, how to use color feedback effectively, and how to narrow down possibilities efficiently."),
            new(ChatRole.Assistant, "I'll explain optimal Wordle strategy and techniques.")
        ];
    }

    [McpServerPrompt(Name = "suggest_starting_word"), Description("Get recommendations for good Wordle starting words")]
    public static string SuggestStartingWordPrompt()
    {
        return "Suggest a good starting word for Wordle based on common letters and effective letter positions. Explain why it's a good choice.";
    }

    [McpServerPrompt(Name = "analyze_board"), Description("Analyze current game state and suggest next moves")]
    public static ChatMessage[] AnalyzeBoardPrompt()
    {
        return
        [
            new(ChatRole.User, "Analyze my current Wordle board and suggest what to try next based on the clues I have."),
            new(ChatRole.Assistant, "Let me check your game status and provide strategic advice.")
        ];
    }

    [McpServerPrompt(Name = "letter_frequency"), Description("Learn about common letters in 5-letter words")]
    public static ChatMessage[] LetterFrequencyPrompt()
    {
        return
        [
            new(ChatRole.User, "What are the most common letters and letter positions in 5-letter English words? Help me understand Wordle letter frequency."),
            new(ChatRole.Assistant, "I'll explain letter frequency analysis for Wordle.")
        ];
    }

    [McpServerPrompt(Name = "guided_play"), Description("Get step-by-step coaching through a Wordle game")]
    public static ChatMessage[] GuidedPlayPrompt()
    {
        return
        [
            new(ChatRole.User, "Help me play Wordle step by step. Start a game, suggest strategies, and explain the reasoning behind good guesses."),
            new(ChatRole.Assistant, "I'll coach you through a complete game with strategic explanations.")
        ];
    }

    [McpServerPrompt(Name = "wordle_rules"), Description("Learn the rules and how to play Wordle")]
    public static string WordleRulesPrompt()
    {
        return "How do I play Wordle? Show me the rules and how the color-coding works.";
    }

    [McpServerPrompt(Name = "elimination_strategy"), Description("Get help with elimination strategy")]
    public static string EliminationStrategyPrompt(
        [Description("Comma-separated list of eliminated letters")] string eliminatedLetters)
    {
        return $"I've ruled out these letters: {eliminatedLetters}. What letters should I try next and what common 5-letter words don't contain these letters?";
    }
}
