namespace RentalSystemUI.Models
{
    /// <summary>
    /// Known user roles and case-insensitive parsing helpers.
    /// Extracted from inline checks (e.g. PropertyService.AddProperty) so role
    /// routing decisions can be unit-tested (no behaviour change).
    /// </summary>
    public static class UserRoles
    {
        public const string Tenant = "Tenant";
        public const string Landlord = "Landlord";

        public static bool IsLandlord(string? userType)
            => string.Equals(userType, Landlord, StringComparison.OrdinalIgnoreCase);

        public static bool IsTenant(string? userType)
            => string.Equals(userType, Tenant, StringComparison.OrdinalIgnoreCase);
    }
}
