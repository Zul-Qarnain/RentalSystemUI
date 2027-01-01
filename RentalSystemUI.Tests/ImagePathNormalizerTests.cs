using RentalSystemUI.Services;
using Xunit;

namespace RentalSystemUI.Tests
{
    /// <summary>
    /// Image path list normalisation used when saving properties
    /// (trim, drop blanks, case-insensitive de-dup, order preserved).
    /// </summary>
    public class ImagePathNormalizerTests
    {
        [Fact]
        public void Null_Input_Returns_Empty()
        {
            Assert.Empty(ImagePathNormalizer.Normalize(null));
        }

        [Fact]
        public void Empty_Input_Returns_Empty()
        {
            Assert.Empty(ImagePathNormalizer.Normalize(new List<string>()));
        }

        [Fact]
        public void Blank_Entries_Are_Dropped()
        {
            var result = ImagePathNormalizer.Normalize(new List<string> { "", "  ", null! });
            Assert.Empty(result);
        }

        [Fact]
        public void Entries_Are_Trimmed()
        {
            var result = ImagePathNormalizer.Normalize(new List<string> { "  a.png  ", "\tb.png\t" });
            Assert.Equal(new List<string> { "a.png", "b.png" }, result);
        }

        [Fact]
        public void Duplicates_Are_Removed_CaseInsensitively_Keeping_First()
        {
            var result = ImagePathNormalizer.Normalize(new List<string> { "A.png", "a.png", "B.png", "A.PNG" });
            Assert.Equal(new List<string> { "A.png", "B.png" }, result);
        }

        [Fact]
        public void Original_Order_Is_Preserved()
        {
            var result = ImagePathNormalizer.Normalize(new List<string> { "c.png", "a.png", "b.png" });
            Assert.Equal(new List<string> { "c.png", "a.png", "b.png" }, result);
        }
    }
}
