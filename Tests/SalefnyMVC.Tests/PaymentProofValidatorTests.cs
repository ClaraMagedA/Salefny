using SalefnyMVC.Services;
using Xunit;

namespace SalefnyMVC.Tests
{
    public class PaymentProofValidatorTests
    {
        [Theory]
        [InlineData("01012345678", "01012345678")]
        [InlineData("01112345678", "01112345678")]
        [InlineData("01212345678", "01212345678")]
        [InlineData("01512345678", "01512345678")]
        [InlineData("+20 101 234 5678", "01012345678")]
        [InlineData("00201012345678", "01012345678")]
        public void Egyptian_mobile_numbers_are_normalized(string input, string expected)
        {
            var result = PaymentProofValidator.ValidateWalletSender(input);
            Assert.True(result.Valid, result.Error);
            Assert.Equal(expected, result.Normalized);
        }

        [Theory]
        [InlineData("")]
        [InlineData("0")]
        [InlineData("0101234567")]      // 10 digits
        [InlineData("010123456789")]    // 12 digits
        [InlineData("02012345678")]     // not an Egyptian prefix
        [InlineData("0101234567a")]
        public void Bad_wallet_numbers_are_rejected(string input)
        {
            Assert.False(PaymentProofValidator.ValidateWalletSender(input).Valid);
        }

        [Theory]
        [InlineData("clara@instapay")]
        [InlineData("clara.maged@instapay.com")]
        [InlineData("01012345678")]
        public void InstaPay_senders_are_accepted(string input)
        {
            Assert.True(PaymentProofValidator.ValidateInstaPaySender(input).Valid);
        }

        [Theory]
        [InlineData("not-an-address")]
        [InlineData("clara@")]
        [InlineData("@instapay")]
        public void Bad_InstaPay_senders_are_rejected(string input)
        {
            Assert.False(PaymentProofValidator.ValidateInstaPaySender(input).Valid);
        }

        [Theory]
        [InlineData("OP-9948271")]
        [InlineData("VF7731904")]
        [InlineData("INV/2026/0098712")]
        public void Realistic_transaction_ids_are_accepted(string input)
        {
            var result = PaymentProofValidator.ValidateTransactionId(input, "01012345678");
            Assert.True(result.Valid, result.Error);
        }

        [Theory]
        [InlineData("")]
        [InlineData("0")]
        [InlineData("10XXX")]
        [InlineData("1,2,3")]
        [InlineData("123456")]
        [InlineData("000000")]
        [InlineData("xxxxxx")]
        [InlineData("test")]
        [InlineData("123456789012")]
        public void Trivial_or_placeholder_transaction_ids_are_rejected(string input)
        {
            Assert.False(PaymentProofValidator.ValidateTransactionId(input, "01012345678").Valid);
        }

        [Fact]
        public void Transaction_id_cannot_equal_the_sender_wallet()
        {
            var result = PaymentProofValidator.ValidateTransactionId("01012345678", "01012345678");
            Assert.False(result.Valid);
        }
    }

    public class IdentityNameMatcherTests
    {
        [Theory]
        [InlineData("كلارا ماجد", "Clara Maged")]
        [InlineData("كلارا ماجد محمد", "Clara Maged")]
        [InlineData("أحمد رامي", "Ahmed Ramy")]
        [InlineData("MAGED CLARA", "Clara Maged")]
        [InlineData("Clara Maged", "Clara Maged")]
        public void Arabic_and_Latin_names_match_through_transliteration(string readName, string profileName)
        {
            Assert.True(IdentityNameMatcher.Matches(readName, profileName));
        }

        [Theory]
        [InlineData("محمد علي", "Clara Maged")]
        [InlineData("كلارا", "Clara Maged")]          // only one name part
        [InlineData("", "Clara Maged")]
        public void Different_or_incomplete_names_are_rejected(string readName, string profileName)
        {
            Assert.False(IdentityNameMatcher.Matches(readName, profileName));
        }

        [Fact]
        public void Arabic_letters_are_detected()
        {
            Assert.True(IdentityNameMatcher.ContainsArabic("كلارا ماجد"));
            Assert.False(IdentityNameMatcher.ContainsArabic("Clara Maged"));
        }

        [Fact]
        public void Name_normalization_unifies_alef_and_teh_marbuta()
        {
            var normalized = IdentityNameMatcher.NormalizeName("أَحْمَد  فاطمة");
            Assert.Equal("احمد فاطمه", normalized);
        }
    }
}
