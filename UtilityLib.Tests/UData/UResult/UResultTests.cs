using UtilityLib.UData.UResult;
using Xunit;
using Xunit.Abstractions;

namespace UtilityLib.Tests.UData.UResult;

public class UResultTests
{
    private readonly ITestOutputHelper _output;

    public UResultTests(ITestOutputHelper output)
    {
        _output = output;
    }

    private UResult<int, string> giveOK(int a)
    {
        return UResult<int, string>.Ok(a);
    }

    private UResult<int, string> giveFail(string a)
    {
        return UResult<int, string>.Fail(a);
    }

    [Fact]
    public void Ok_ShouldBeSuccess()
    {
        var result = giveOK(21);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Ok_ShouldBeCorrectReturn()
    {
        var result = giveOK(21);

        Assert.StrictEqual<int>(21, result.Value);
    }

    [Fact]
    public void Ok_ShouldBeNotFailure()
    {
        var result = giveOK(21);

        Assert.False(result.IsFailure);
    }

    [Fact]
    public void Fail_ShouldBeFailure()
    {
        var result = giveFail("this is an error!");

        Assert.True(result.IsFailure);
    }

    [Fact]
    public void Fail_ShouldBeCorrectReturn()
    {
        var result = giveFail("this is an error!");

        Assert.Equal("this is an error!", result.Error);
    }

    [Fact]
    public void Fail_ShouldBeNotSuccess()
    {
        var result = giveFail("this is an error!");

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void Value_ShouldThrowOnFailure()
    {
        var result = giveFail("this is an error!");

        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public void Error_ShouldThrowOnSuccess()
    {
        var result = giveOK(21);

        Assert.Throws<InvalidOperationException>(() => result.Error);
    }
}
