using NUnit.Framework;
using UnityEcosystem.Core.Save;

namespace UnityEcosystem.Tests
{
    public class SaveSystemTests
    {
        [System.Serializable]
        private class TestSaveObject
        {
            public string Name;
            public int Score;
        }

        private const string TestKey = "UnitTestSaveProfile";
        private JsonSaveProvider _provider;

        [SetUp]
        public void Setup()
        {
            _provider = new JsonSaveProvider(encrypt: true);
            _provider.Delete(TestKey);
        }

        [TearDown]
        public void TearDown()
        {
            _provider?.Delete(TestKey);
        }

        [Test]
        public void EncryptionUtils_EncryptAndDecrypt_ReturnsOriginalString()
        {
            // Arrange
            string original = "StandardGameSaveContent123!@#";

            // Act
            string encrypted = EncryptionUtils.Encrypt(original);
            string decrypted = EncryptionUtils.Decrypt(encrypted);

            // Assert
            Assert.AreNotEqual(original, encrypted);
            Assert.AreEqual(original, decrypted);
        }

        [Test]
        public void SaveSystem_SaveAndLoad_MaintainsDataIntegrity()
        {
            // Arrange
            var saveObj = new TestSaveObject { Name = "Hero", Score = 9999 };

            // Act
            _provider.Save(TestKey, saveObj);
            var loadedObj = _provider.Load<TestSaveObject>(TestKey);

            // Assert
            Assert.IsNotNull(loadedObj);
            Assert.AreEqual("Hero", loadedObj.Name);
            Assert.AreEqual(9999, loadedObj.Score);
        }
    }
}
