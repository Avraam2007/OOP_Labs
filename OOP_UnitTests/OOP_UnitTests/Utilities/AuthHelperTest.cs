using Microsoft.VisualStudio.TestTools.UnitTesting;
using NOptional;
using OOP_Main.Utilities;
using OOP_Main.Entities;

namespace OOP_UnitTests.Utilities {
    [TestClass]
    public class AuthHelperTest {
        #region User Role Helper Tests

        [TestMethod]
        public void CheckIfUserIsAdmin_VariousUsersAndOptionals_ReturnsExpectedResult() {
            var admin = new User(1, "Admin", "pass1234", isAdmin: true);
            var customer = new User(2, "Customer", "pass1234", isAdmin: false);

            Assert.IsTrue(AuthHelper.CheckIfUserIsAdmin(admin));
            Assert.IsFalse(AuthHelper.CheckIfUserIsAdmin(customer));
            Assert.IsFalse(AuthHelper.CheckIfUserIsAdmin((User)null));

            Assert.IsTrue(AuthHelper.CheckIfUserIsAdmin(Optional.Of(admin)));
            Assert.IsFalse(AuthHelper.CheckIfUserIsAdmin(Optional.Empty<User>()));
        }

        #endregion
    }
}
