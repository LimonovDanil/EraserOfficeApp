using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EraserOfficeApp.DB;

namespace EraserOfficeApp.Models
{
    public static class UserSession
    {
        public static Users CurrentUser { get; set; }
        public static Clients CurrentClient { get; set; }
        public static int CurrentRoleID => CurrentUser?.RoleID ?? 0;
        public static bool IsAdmin => CurrentRoleID == 1;
        public static bool IsManager => CurrentRoleID == 2;
        public static bool IsClient => CurrentRoleID == 3;
        public static bool IsTechnician => CurrentRoleID == 4;
    }
}
