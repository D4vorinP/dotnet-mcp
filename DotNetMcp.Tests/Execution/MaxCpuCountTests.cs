using DotNetMcp;
using Xunit;

namespace DotNetMcp.Tests;

public class MaxCpuCountTests
{
    [Theory]
    [InlineData("build \"App.slnx\" -v quiet")]
    [InlineData("test \"App.Tests.csproj\"")]
    [InlineData("publish \"App.csproj\" -c Release")]
    [InlineData("pack \"Lib.csproj\"")]
    [InlineData("clean \"App.slnx\"")]
    public void ApplyMaxCpuCount_WithLimit_AppendsSwitchToMSBuildCommands(string arguments)
    {
        var result = DotNetCommandExecutor.ApplyMaxCpuCount(arguments, "8");

        Assert.Equal(arguments + " -maxcpucount:8", result);
    }

    [Theory]
    [InlineData("--version")]
    [InlineData("new console -n App")]
    [InlineData("add package Newtonsoft.Json")]
    [InlineData("run --project App.csproj")]
    public void ApplyMaxCpuCount_WithLimit_LeavesOtherCommandsUnchanged(string arguments)
    {
        Assert.Equal(arguments, DotNetCommandExecutor.ApplyMaxCpuCount(arguments, "8"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-2")]
    [InlineData("eight")]
    public void ApplyMaxCpuCount_WithoutValidLimit_LeavesBuildUnchanged(string? limit)
    {
        Assert.Equal("build \"App.slnx\"", DotNetCommandExecutor.ApplyMaxCpuCount("build \"App.slnx\"", limit));
    }
}
