using RentalSystemUI.Models;

namespace RentalSystemUI.Services
{
    /// <summary>
    /// Pure builder for the WHERE clause and parameters used by
    /// PropertyService.SearchProperties. Extracted verbatim from the SQL
    /// construction (no behaviour change) so the filter-to-query mapping can be
    /// unit-tested without a database.
    ///
    /// Notes carried over from the original code:
    /// - OnlyAvailable intentionally adds no clause (booked properties are shown too).
    /// - RequiresAC / WasherDryer / ParkingSpot are ignored for now.
    /// </summary>
    public static class PropertySearchQueryBuilder
    {
        public static (string WhereSql, IReadOnlyDictionary<string, object> Parameters) Build(PropertySearchFilter? filter)
        {
            filter ??= PropertySearchFilter.Default;

            var where = new List<string>();
            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                where.Add("(p.City LIKE @q OR p.Address LIKE @q OR p.Title LIKE @q)");
                parameters["@q"] = "%" + filter.SearchText.Trim() + "%";
            }

            if (filter.MaxMonthlyRent.HasValue)
            {
                where.Add("p.RentAmount <= @maxRent");
                parameters["@maxRent"] = filter.MaxMonthlyRent.Value;
            }

            if (filter.Bedrooms.HasValue)
            {
                where.Add("p.Rooms >= @rooms");
                parameters["@rooms"] = filter.Bedrooms.Value;
            }

            if (filter.Kitchens.HasValue)
            {
                where.Add("p.Kitchen >= @kitchen");
                parameters["@kitchen"] = filter.Kitchens.Value;
            }

            if (filter.Washrooms.HasValue)
            {
                where.Add("p.WashRoom >= @wash");
                parameters["@wash"] = filter.Washrooms.Value;
            }

            if (filter.Corridors.HasValue)
            {
                where.Add("(COL_LENGTH('PROPERTIES','Corridors') IS NULL OR p.Corridors >= @corridors)");
                parameters["@corridors"] = filter.Corridors.Value;
            }

            if (filter.MinSquareFeet.HasValue && filter.MinSquareFeet.Value > 0)
            {
                where.Add("(COL_LENGTH('PROPERTIES','SquareFeet') IS NULL OR p.SquareFeet >= @sqft)");
                parameters["@sqft"] = filter.MinSquareFeet.Value;
            }

            // Pet filter: only applied when explicitly requested (true)
            if (filter.PetFriendly.HasValue && filter.PetFriendly.Value)
            {
                where.Add("p.IsPetAllowed = 1");
            }

            var whereSql = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty;
            return (whereSql, parameters);
        }
    }
}
