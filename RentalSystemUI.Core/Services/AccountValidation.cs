namespace RentalSystemUI.Services
{
    /// <summary>
    /// Pure validation helpers for profile/password input. Extracted from UserService
    /// (no behaviour change) so the rules can be unit-tested without a database.
    /// </summary>
    public static class AccountValidation
    {
        /// <summary>Validates the profile name/email required check. Error message matches the original inline check.</summary>
        public static bool TryValidateProfile(string? fullName, string? email, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                error = "Name and email are required.";
                return false;
            }
            return true;
        }

        /// <summary>Validates the current/new password required check and minimum length. Error messages match the original inline checks.</summary>
        public static bool TryValidateNewPassword(string? currentPasswordPlain, string? newPasswordPlain, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(currentPasswordPlain) || string.IsNullOrWhiteSpace(newPasswordPlain))
            {
                error = "Please fill both current and new password.";
                return false;
            }

            if (newPasswordPlain.Trim().Length < 6)
            {
                error = "New password must be at least 6 characters.";
                return false;
            }

            return true;
        }
    }
}
