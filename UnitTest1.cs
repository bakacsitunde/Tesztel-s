using NUnit.Framework;
using TextUtilities;

namespace TextUtilitiesTests
{
    public class TextHelperTests
    {

        [Test]
        public void GetLength_Test()
        {
            TextHelper helper = new TextHelper();

            int result = helper.GetLength("hello");

            Assert.AreEqual(5, result);
        }

        [Test]
        public void ToUpperCase_Test()
        {
            TextHelper helper = new TextHelper();

            string result = helper.ToUpperCase("hello");

            Assert.AreEqual("HELLO", result);
        }

        [Test]
        public void IsEmpty_Test()
        {
            TextHelper helper = new TextHelper();

            bool result = helper.IsEmpty("");

            Assert.IsTrue(result);
        }

        [Test]
        public void ContainsWord_Test()
        {
            TextHelper helper = new TextHelper();

            bool result = helper.ContainsWord("hello world", "world");

            Assert.IsTrue(result);
        }

        [Test]
        public void AddExclamation_Test()
        {
            TextHelper helper = new TextHelper();

            string result = helper.AddExclamation("hello");

            Assert.AreEqual("hello!", result);
        }

    }
}