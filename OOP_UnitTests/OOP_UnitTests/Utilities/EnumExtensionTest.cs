using Microsoft.VisualStudio.TestTools.UnitTesting;
using OOP_Main.Utilities;

namespace OOP_UnitTests.Utilities {
    [TestClass]
    public class EnumExtensionTest {
        #region Enum Tests

        private enum SampleTestEnum {
            [System.ComponentModel.Description("First Option Description")]
            WithDescription,
            WithoutDescription
        }

        [TestMethod]
        public void GetEnumDescription_EnumWithDescriptionAttribute_ReturnsAttributeText() {
            string description = MenuOptionExtensions.GetDescription(SampleTestEnum.WithDescription);

            Assert.AreEqual("First Option Description", description);
        }

        [TestMethod]
        public void GetEnumDescription_EnumWithoutDescriptionAttribute_ReturnsEnumName() {
            string description = MenuOptionExtensions.GetDescription(SampleTestEnum.WithoutDescription);

            Assert.AreEqual("WithoutDescription", description);
        }

        [TestMethod]
        public void GetEnumDescription_UndefinedEnumValue_ReturnsNumericString() {
            string description = MenuOptionExtensions.GetDescription((SampleTestEnum)999);

            Assert.AreEqual("999", description);
        }

        #endregion
    }
}
