using Kandado_LoginSystem.Helpers;
using Xunit;

namespace Kandado.Tests;

public class PasswordValidatorTests
{
    [Theory]
    [InlineData("user@example.com", true)]
    [InlineData("a.b+c@sub.domain.co", true)]
    [InlineData("", false)]
    [InlineData("plainaddress", false)]
    [InlineData("@example.com", false)]
    [InlineData("user@", false)]
    [InlineData("user@example", false)]
    [InlineData("user@@example.com", false)]
    [InlineData("user@example..com", false)]
    [InlineData("user@.com", false)]
    [InlineData(" user@example.com ", true)]
    public void IsValidEmail_ChecksFormat(string email, bool expected)
    {
        Assert.Equal(expected, PasswordValidator.IsValidEmail(email));
    }

    [Fact]
    public void Check_EmptyPassword_MeetsNoRules()
    {
        var check = PasswordValidator.Check("");
        Assert.False(check.IsValid);
        Assert.Equal(0, check.MetCount);
        Assert.Equal("Weak", check.StrengthLabel);
    }

    [Fact]
    public void Check_AllRulesMet_IsStrongAndValid()
    {
        var check = PasswordValidator.Check("Kandado#2026");
        Assert.True(check.IsValid);
        Assert.Equal(5, check.MetCount);
        Assert.Equal("Strong", check.StrengthLabel);
    }

    [Fact]
    public void Check_ShortSimplePassword_IsWeak()
    {
        var check = PasswordValidator.Check("abc");
        Assert.False(check.IsValid);
        Assert.Equal(1, check.MetCount); // only lowercase is met
        Assert.Equal("Weak", check.StrengthLabel);
    }

    [Fact]
    public void Check_FourRules_IsFair()
    {
        var check = PasswordValidator.Check("kandado26");
        Assert.False(check.IsValid);
        Assert.Equal(3, check.MetCount); // min length + lowercase + digit
        Assert.Equal("Fair", check.StrengthLabel);
    }
}

public class BackupCodeGeneratorTests
{
    [Fact]
    public void Generate_HasExpectedFormat()
    {
        var code = BackupCodeGenerator.Generate();
        Assert.Matches("^[A-Z2-9]{4}-[A-Z2-9]{4}$", code);
        Assert.True(BackupCodeGenerator.IsCorrectFormat(code));
    }

    [Fact]
    public void Generate_HasNoConfusingCharacters()
    {
        for (var i = 0; i < 200; i++)
        {
            var code = BackupCodeGenerator.Normalize(BackupCodeGenerator.Generate());
            Assert.DoesNotContain('0', code);
            Assert.DoesNotContain('O', code);
            Assert.DoesNotContain('1', code);
            Assert.DoesNotContain('I', code);
            Assert.DoesNotContain('L', code);
        }
    }

    [Fact]
    public void Generate_IsDifferentEachTime()
    {
        var codes = Enumerable.Range(0, 20).Select(_ => BackupCodeGenerator.Generate()).ToHashSet();
        Assert.True(codes.Count > 15);
    }

    [Fact]
    public void Normalize_IgnoresDashCaseAndSpaces()
    {
        Assert.Equal("ABCD2345", BackupCodeGenerator.Normalize("abcd-2345"));
        Assert.Equal("ABCD2345", BackupCodeGenerator.Normalize(" abcd 2345 "));
    }

    [Fact]
    public void Hash_IsStableAndMatchesNormalizedInput()
    {
        var hash1 = BackupCodeGenerator.Hash("abcd-2345");
        var hash2 = BackupCodeGenerator.Hash("ABCD2345");
        Assert.Equal(hash1, hash2);
        Assert.Equal(64, hash1.Length);
        Assert.NotEqual(hash1, BackupCodeGenerator.Hash("ABCD2346"));
    }

    [Fact]
    public void IsCorrectFormat_NeedsEightCharacters()
    {
        Assert.True(BackupCodeGenerator.IsCorrectFormat("ABCD-2345"));
        Assert.False(BackupCodeGenerator.IsCorrectFormat("ABCD-234"));
        Assert.False(BackupCodeGenerator.IsCorrectFormat("ABCD-23456"));
        Assert.False(BackupCodeGenerator.IsCorrectFormat(""));
    }
}
