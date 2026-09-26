using DotNetMcp;
using Xunit;

namespace DotNetMcp.Tests;

public class ConfirmDestructiveTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("true")]
    [InlineData("yes")]
    public void ShouldConfirmDestructive_WithElicitation_AsksUnlessTurnedOff(string? setting)
    {
        Assert.True(DotNetCliTools.ShouldConfirmDestructive(clientSupportsElicitation: true, setting));
    }

    [Theory]
    [InlineData("false")]
    [InlineData("False")]
    [InlineData(" FALSE ")]
    [InlineData("0")]
    public void ShouldConfirmDestructive_TurnedOff_DoesNotAsk(string setting)
    {
        Assert.False(DotNetCliTools.ShouldConfirmDestructive(clientSupportsElicitation: true, setting));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("true")]
    public void ShouldConfirmDestructive_WithoutElicitation_NeverAsks(string? setting)
    {
        Assert.False(DotNetCliTools.ShouldConfirmDestructive(clientSupportsElicitation: false, setting));
    }
}
