using RentalSystemUI.Services;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// Pure validation helpers extracted from UserService (profile/password rules).
    /// </summary>
    public class AccountValidationTests
    {
        [Theory]
        [InlineData(null, "a@b.com")]
        [InlineData("", "a@b.com")]
        [InlineData("   ", "a@b.com")]
        [InlineData("John", null)]
        [InlineData("John", "")]
        [InlineData("John", "  ")]
        public void TryValidateProfile_Rejects_Missing_Name_Or_Email(string? name, string? email)
        {
            var ok = AccountValidation.TryValidateProfile(name, email, out var error);
            Assert.False(ok);
            Assert.Equal("Name and email are required.", error);
        }

        [Fact]
        public void TryValidateProfile_Accepts_Valid_Input()
        {
            var ok = AccountValidation.TryValidateProfile("John Doe", "john@example.com", out var error);
            Assert.True(ok);
            Assert.Equal(string.Empty, error);
        }

        [Theory]
        [InlineData(null, "password1")]
        [InlineData("", "password1")]
        [InlineData("   ", "password1")]
        [InlineData("current", null)]
        [InlineData("current", "")]
        [InlineData("current", "   ")]
        public void TryValidateNewPassword_Rejects_Missing_Passwords(string? current, string? next)
        {
            var ok = AccountValidation.TryValidateNewPassword(current, next, out var error);
            Assert.False(ok);
            Assert.Equal("Please fill both current and new password.", error);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("  abc  ")] // trimmed length is what counts
        public void TryValidateNewPassword_Rejects_Short_Password(string next)
        {
            var ok = AccountValidation.TryValidateNewPassword("current", next, out var error);
            Assert.False(ok);
            Assert.Equal("New password must be at least 6 characters.", error);
        }

        [Theory]
        [InlineData("abcdef")]
        [InlineData("password1")]
        [InlineData("  abcdef  ")]
        public void TryValidateNewPassword_Accepts_Length_6_Or_More(string next)
        {
            var ok = AccountValidation.TryValidateNewPassword("current", next, out var error);
            Assert.True(ok);
            Assert.Equal(string.Empty, error);
        }
    }
}
