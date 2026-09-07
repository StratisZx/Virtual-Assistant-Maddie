using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mady
{
    public static class CurrentUser
    {
        public static int ID { get; set; }

        public static string Username { get; set; }

        public static void Logout()
        {
            ID = 0;
            Username = null;
        }
    }
}
