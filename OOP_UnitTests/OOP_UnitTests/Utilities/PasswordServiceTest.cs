using Microsoft.VisualStudio.TestTools.UnitTesting;
using OOP_Main.Entities;
using OOP_Main.Utilities;

namespace OOP_UnitTests.Utilities {
    [TestClass]
    public class PasswordServiceTest {
        [TestMethod]
        [TestCategory("HashPassword")]
        public void HashPassword_ValidString_ReturnsExpectedSha256Hex() {
            string expectedHash = "ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f";

            string actualHash = PasswordService.HashPassword("password123");

            Assert.AreEqual(expectedHash, actualHash);
        }

        [TestMethod]
        [TestCategory("HashPassword")]
        public void HashPassword_DifferentCasing_ReturnsDifferentHashes() {
            string hashLower = PasswordService.HashPassword("secret");
            string hashUpper = PasswordService.HashPassword("Secret");

            Assert.AreNotEqual(hashLower, hashUpper);
        }

        [TestMethod]
        [TestCategory("CheckPassword")]
        public void CheckPassword_CorrectPassword_ReturnsTrue() {
            string rawPassword = "MySecurePassword!";
            string hashedPassword = PasswordService.HashPassword(rawPassword);
            var user = new User(1, "testuser", hashedPassword);

            bool isValid = PasswordService.CheckPassword(rawPassword, user);

            Assert.IsTrue(isValid);
        }

        [TestMethod]
        [TestCategory("CheckPassword")]
        public void CheckPassword_IncorrectPassword_ReturnsFalse() {
            string hashedPassword = PasswordService.HashPassword("CorrectPassword");
            var user = new User(1, "testuser", hashedPassword);

            bool isValid = PasswordService.CheckPassword("WrongPassword", user);

            Assert.IsFalse(isValid);
        }
    }
}
