using RentalSystemUI.Models;
using RentalSystemUI.Services;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// PropertySearchFilter -> SQL WHERE mapping, extracted from PropertyService.SearchProperties.
    /// </summary>
    public class PropertySearchQueryBuilderTests
    {
        [Fact]
        public void Default_Filter_Produces_No_Where_Clause_And_No_Parameters()
        {
            var (where, parameters) = PropertySearchQueryBuilder.Build(PropertySearchFilter.Default);
            Assert.Equal(string.Empty, where);
            Assert.Empty(parameters);
        }

        [Fact]
        public void Null_Filter_Behaves_Like_Default()
        {
            var (where, parameters) = PropertySearchQueryBuilder.Build(null);
            Assert.Equal(string.Empty, where);
            Assert.Empty(parameters);
        }

        [Fact]
        public void SearchText_Produces_Like_Clause_With_Trimmed_Pattern()
        {
            var filter = new PropertySearchFilter { SearchText = "  Dhaka  " };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(" WHERE (p.City LIKE @q OR p.Address LIKE @q OR p.Title LIKE @q)", where);
            Assert.Equal("%Dhaka%", parameters["@q"]);
        }

        [Fact]
        public void Whitespace_Only_SearchText_Is_Ignored()
        {
            var filter = new PropertySearchFilter { SearchText = "   " };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(string.Empty, where);
            Assert.Empty(parameters);
        }

        [Fact]
        public void MaxMonthlyRent_Produces_Rent_Clause()
        {
            var filter = new PropertySearchFilter { MaxMonthlyRent = 15000m };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(" WHERE p.RentAmount <= @maxRent", where);
            Assert.Equal(15000m, parameters["@maxRent"]);
        }

        [Theory]
        [InlineData("Bedrooms", "p.Rooms >= @rooms", "@rooms")]
        [InlineData("Kitchens", "p.Kitchen >= @kitchen", "@kitchen")]
        [InlineData("Washrooms", "p.WashRoom >= @wash", "@wash")]
        public void Room_Style_Filters_Produce_Ge_Clauses(string propertyName, string expectedClause, string expectedParam)
        {
            var filter = new PropertySearchFilter();
            typeof(PropertySearchFilter).GetProperty(propertyName)!.SetValue(filter, 2);
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(" WHERE " + expectedClause, where);
            Assert.Equal(2, parameters[expectedParam]);
        }

        [Fact]
        public void Corridors_Produces_ColumnExists_Aware_Clause()
        {
            var filter = new PropertySearchFilter { Corridors = 1 };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(" WHERE (COL_LENGTH('PROPERTIES','Corridors') IS NULL OR p.Corridors >= @corridors)", where);
            Assert.Equal(1, parameters["@corridors"]);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void MinSquareFeet_NonPositive_Is_Ignored(int sqft)
        {
            var filter = new PropertySearchFilter { MinSquareFeet = sqft };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(string.Empty, where);
            Assert.Empty(parameters);
        }

        [Fact]
        public void MinSquareFeet_Positive_Produces_Sqft_Clause()
        {
            var filter = new PropertySearchFilter { MinSquareFeet = 800 };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(" WHERE (COL_LENGTH('PROPERTIES','SquareFeet') IS NULL OR p.SquareFeet >= @sqft)", where);
            Assert.Equal(800, parameters["@sqft"]);
        }

        [Fact]
        public void PetFriendly_True_Produces_Pet_Clause()
        {
            var filter = new PropertySearchFilter { PetFriendly = true };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(" WHERE p.IsPetAllowed = 1", where);
            Assert.Empty(parameters); // no parameter needed for this clause
        }

        [Fact]
        public void PetFriendly_False_Is_Ignored()
        {
            var filter = new PropertySearchFilter { PetFriendly = false };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(string.Empty, where);
            Assert.Empty(parameters);
        }

        [Fact]
        public void RequiresAC_Is_Ignored_Even_When_Set()
        {
            var filter = new PropertySearchFilter { RequiresAC = true };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(string.Empty, where);
            Assert.Empty(parameters);
        }

        [Fact]
        public void OnlyAvailable_Is_Intentionally_A_NoOp()
        {
            var filter = new PropertySearchFilter { OnlyAvailable = true };
            var (where, _) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(string.Empty, where);

            var filter2 = new PropertySearchFilter { OnlyAvailable = false, MaxMonthlyRent = 1000m };
            var (where2, _) = PropertySearchQueryBuilder.Build(filter2);
            Assert.Equal(" WHERE p.RentAmount <= @maxRent", where2);
        }

        [Fact]
        public void Combined_Filters_Are_Joined_With_And_In_Fixed_Order()
        {
            var filter = new PropertySearchFilter
            {
                SearchText = "dhaka",
                MaxMonthlyRent = 20000m,
                Bedrooms = 3,
                PetFriendly = true,
            };
            var (where, parameters) = PropertySearchQueryBuilder.Build(filter);
            Assert.Equal(
                " WHERE (p.City LIKE @q OR p.Address LIKE @q OR p.Title LIKE @q)" +
                " AND p.RentAmount <= @maxRent" +
                " AND p.Rooms >= @rooms" +
                " AND p.IsPetAllowed = 1",
                where);
            // PetFriendly uses a literal `p.IsPetAllowed = 1` (no parameter), matching
            // PetFriendly_True_Produces_Pet_Clause and the original WHERE construction.
            Assert.Equal(3, parameters.Count);
            Assert.Equal("%dhaka%", parameters["@q"]);
            Assert.Equal(20000m, parameters["@maxRent"]);
            Assert.Equal(3, parameters["@rooms"]);
        }
    }
}
