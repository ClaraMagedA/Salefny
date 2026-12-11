using SalefnyMVC.Services;
using Xunit;

namespace SalefnyMVC.Tests
{
    public class EgyptianNationalIdTests
    {
        private static readonly DateTime Today = new(2026, 12, 5);

        [Theory]
        [InlineData("29001010100013")] // born 1990-01-01, Cairo, male
        [InlineData("30501150201244")] // born 2005-01-15, Alexandria, female
        [InlineData("29912312112345")] // born 1999-12-31, Giza
        public void Valid_ids_are_accepted(string id)
        {
            var result = EgyptianNationalId.Check(id, Today);
            Assert.True(result.Valid, result.Error);
        }

        [Theory]
        [InlineData("19001010100013")] // century digit 1
        [InlineData("29013320100013")] // month 13
        [InlineData("29002300100013")] // 30 February
        [InlineData("29001019900013")] // governorate 99
        [InlineData("2900101010001")]  // 13 digits
        [InlineData("3101010010001A")] // not digits
        [InlineData("31001010100013")] // born 2010: under 18
        [InlineData("39901010100013")] // born in the future (2099)
        public void Bad_ids_are_rejected(string id)
        {
            Assert.False(EgyptianNationalId.Check(id, Today).Valid);
        }

        [Fact]
        public void Gender_comes_from_the_13th_digit()
        {
            Assert.True(EgyptianNationalId.Check("29001010100013", Today).IsMale);
            Assert.False(EgyptianNationalId.Check("30501150201244", Today).IsMale);
        }

        [Fact]
        public void Name_with_an_extra_part_matches_but_a_single_shared_token_does_not()
        {
            var profile = new[] { "نورهان", "رمضان", "حسن" };
            Assert.True(EgyptianNationalId.NameMatches(new[] { "نورهان", "رمضان", "حسن", "همشري" }, profile));
            Assert.True(EgyptianNationalId.NameMatches(new[] { "حسن", "نورهان", "رمضان" }, profile));
            Assert.False(EgyptianNationalId.NameMatches(new[] { "محمد", "رمضان", "علي" }, profile));
            Assert.False(EgyptianNationalId.NameMatches(new[] { "نورهان" }, profile));
        }

        [Fact]
        public void A_profile_name_in_another_script_is_flagged_for_review_not_rejected()
        {
            // The reported case: the profile says "bella", the card is Arabic.
            Assert.Equal(EgyptianNationalId.NameCheck.DifferentScript,
                EgyptianNationalId.CheckName("نورهان رمضان حسن محمد", "bella"));
            Assert.Equal(EgyptianNationalId.NameCheck.DifferentScript,
                EgyptianNationalId.CheckName("Nourhan Ramadan Hassan", "نورهان رمضان"));
        }

        [Fact]
        public void Same_script_names_are_compared_as_before()
        {
            Assert.Equal(EgyptianNationalId.NameCheck.Matched,
                EgyptianNationalId.CheckName("نورهان رمضان حسن محمد", "نورهان رمضان حسن"));
            Assert.Equal(EgyptianNationalId.NameCheck.Mismatch,
                EgyptianNationalId.CheckName("مريم عبد الرحمن سيد", "نورهان رمضان حسن"));
            Assert.Equal(EgyptianNationalId.NameCheck.Matched,
                EgyptianNationalId.CheckName("Nourhan Ramadan Hassan", "Nourhan Ramadan"));
            Assert.Equal(EgyptianNationalId.NameCheck.Mismatch,
                EgyptianNationalId.CheckName("Mariam Abdelrahman", "Nourhan Ramadan"));
        }

        [Fact]
        public void Spelling_variants_of_the_same_arabic_name_still_match()
        {
            // OCR drops hamzas and tatweel, and ta marbuta is often printed as ha.
            Assert.Equal(EgyptianNationalId.NameCheck.Matched,
                EgyptianNationalId.CheckName("أحمد فاطمة", "احمد فاطمه"));
            Assert.Equal(EgyptianNationalId.NameCheck.Matched,
                EgyptianNationalId.CheckName("نــورهان رمضان", "نورهان رمضان"));
        }

        [Fact]
        public void An_empty_name_is_unreadable_not_a_mismatch()
        {
            Assert.Equal(EgyptianNationalId.NameCheck.Unreadable,
                EgyptianNationalId.CheckName("", "نورهان رمضان"));
            Assert.Equal(EgyptianNationalId.NameCheck.Unreadable,
                EgyptianNationalId.CheckName("نورهان رمضان", " "));
        }

        [Theory]
        [InlineData("نورهان", "arabic")]
        [InlineData("bella", "latin")]
        [InlineData("bella نورهان", "mixed")]
        [InlineData("", "none")]
        public void Script_is_detected(string value, string expected)
        {
            Assert.Equal(expected, EgyptianNationalId.ScriptOf(value));
        }

        [Fact]
        public void Image_signature_must_match_the_extension()
        {
            var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0 };
            var jpg = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0, 0, 0, 0, 0 };
            Assert.True(EgyptianNationalId.HasImageSignature(png, ".png"));
            Assert.True(EgyptianNationalId.HasImageSignature(jpg, ".jpg"));
            Assert.False(EgyptianNationalId.HasImageSignature(png, ".jpg"));
            Assert.False(EgyptianNationalId.HasImageSignature(new byte[12], ".webp"));
        }
    }
}
