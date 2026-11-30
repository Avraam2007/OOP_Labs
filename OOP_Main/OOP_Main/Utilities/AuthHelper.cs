using NOptional;
using OOP_Main.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Main.Utilities {
    public class AuthHelper {
        public static bool CheckIfUserIsAdmin(IOptional<User> currentUser) {
            return currentUser.HasValue() && currentUser.Value.IsAdmin();
        }
        public static bool CheckIfUserIsAdmin(User currentUser) => CheckIfUserIsAdmin(Optional.OfNullable(currentUser));
    }
}
