using OOP_Main.States;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace OOP_Main.Utilities {
    public enum MenuOption {
        [Description("Back to menu")] BackToMenu,
        [Description("Show users")] ShowUsers,
        [Description("Show orders")] ShowOrders,
        [Description("Show suppliers")] ShowSuppliers,
        [Description("Search products")] SearchProducts,
        [Description("Show products by category")] ShowProductsCategory,
        [Description("Show all products")] ShowProducts,
        [Description("My account")] MyAccount,
        [Description("Create order")] CreateOrder,
        [Description("Add product")] AddProduct,
        [Description("Add supplier")] AddSupplier,
        [Description("Change product field")] ChangeProductPrice,
        [Description("Change order field")] ChangeOrderField,
        [Description("Change supplier field")] ChangeSupplierField,
        [Description("Change user field")] ChangeUserField,
        [Description("Delete product")] DeleteProduct,
        [Description("Delete user")] DeleteUser,
        [Description("Delete supplier")] DeleteSupplier,
        [Description("Delete order")] DeleteOrder,
        [Description("Sign up")] SignUp,
        [Description("Log in")] LogIn,
        [Description("Quit")] Quit
    }

    public static class MenuOptionExtensions {
        public static string GetDescription(Enum value) {
            FieldInfo fi = value.GetType().GetField(value.ToString());
            if (fi == null) return value.ToString();
            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : value.ToString();
        }
    }
}
