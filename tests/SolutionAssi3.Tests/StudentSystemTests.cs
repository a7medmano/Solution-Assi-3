using Xunit;

namespace SolutionAssi3.Tests;

/// <summary>The student system's menu, driven the way a person drives it.</summary>
public sealed class StudentSystemTests
{
    /// <summary>Protects the empty case: showing students before any exist says so instead of printing nothing.</summary>
    [Fact]
    public void Showing_students_before_any_exist_says_there_are_none()
    {
        var (exit, output) = AppRunner.Run("Solution Assi 3", "5", "10");

        Assert.Equal(0, exit);
        Assert.Contains("No students found.", output);
        Assert.Contains("Goodbye!", output);
    }

    /// <summary>Protects exit: the last option ends the program instead of looping forever.</summary>
    [Fact]
    public void Exit_ends_the_program()
    {
        var (exit, output) = AppRunner.Run("Solution Assi 3", "10");

        Assert.Equal(0, exit);
        Assert.Contains("Goodbye!", output);
    }
}
