using RentalSystemUI.Models;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// Role parsing / routing decisions (case-insensitive, null-safe, not trimmed -
    /// matching the original string.Equals(..., OrdinalIgnoreCase) semantics).
    /// </summary>
    public class UserRolesTests
    {
        [Theory]
        [InlineData("Landlord")]
        [InlineData("landlord")]
        [InlineData("LANDLORD")]
        public void IsLandlord_Accepts_CaseInsensitive(string userType)
        {
            Assert.True(UserRoles.IsLandlord(userType));
        }

        [Fact]
        public void IsLandlord_Rejects_Tenant_Null_Empty_And_Untrimmed()
        {
            Assert.False(UserRoles.IsLandlord("Tenant"));
            Assert.False(UserRoles.IsLandlord(null));
            Assert.False(UserRoles.IsLandlord(""));
            Assert.False(UserRoles.IsLandlord("  Landlord  ")); // not trimmed, matches original semantics
        }

        [Theory]
        [InlineData("Tenant")]
        [InlineData("tenant")]
        [InlineData("TENANT")]
        public void IsTenant_Accepts_CaseInsensitive(string userType)
        {
            Assert.True(UserRoles.IsTenant(userType));
        }

        [Fact]
        public void IsTenant_Rejects_Landlord_And_Null()
        {
            Assert.False(UserRoles.IsTenant("Landlord"));
            Assert.False(UserRoles.IsTenant(null));
        }

        [Fact]
        public void Constants_HaveExpectedValues_And_User_Default_Matches()
        {
            Assert.Equal("Tenant", UserRoles.Tenant);
            Assert.Equal("Landlord", UserRoles.Landlord);
            Assert.Equal(UserRoles.Tenant, new User().UserType);
        }
    }
}
