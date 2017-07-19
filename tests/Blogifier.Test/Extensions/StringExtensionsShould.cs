using Blogifier.Core.Extensions;
using Xunit;

namespace Blogifier.Test.Extensions
{
    public class StringExtensionsShould
    {
        [Theory]
        [InlineData("")]
        [InlineData("abcdefg")]
        public void IgnoreConnectionStringWithNo[REDACTED-kv_secret](string conn)
        {
            Assert.Equal(conn, conn.Mask[REDACTED-kv_secret]());
        }

        [Theory]
        [InlineData("Persist Security Info=False;User ID=tester;[REDACTED-kv_secret]=One@pass99;MultipleActiveResultSets=False;")]
        [InlineData("Persist Security Info=False;User ID=tester;password=One@pass99;MultipleActiveResultSets=False;")]
        [InlineData("Persist Security Info=False;User ID=tester;PASSWORD=One@pass99;MultipleActiveResultSets=False;")]
        [InlineData("Persist Security Info=False;User ID=tester;MultipleActiveResultSets=False;[REDACTED-kv_secret]=One@pass99;")]
        [InlineData("[REDACTED-kv_secret]=One@pass99;Persist Security Info=False;User ID=tester;MultipleActiveResultSets=False;")]
        public void Replace[REDACTED-kv_secret]FromConnectionString(string conn)
        {
            var result = conn.Mask[REDACTED-kv_secret]();
            Assert.False(result.Contains("One@pass99"));
            Assert.True(result.Contains("[REDACTED-kv_secret]=******"));
        }
    }
}
