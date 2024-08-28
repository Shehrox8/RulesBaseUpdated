using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rule.DalEfCore
{
    public static class GlobalVariable
    {
        public static string UserName { get; set; }
        public static string Default_Schema { get; set; }
        public static string Target_Schema { get; set; }

    }
    public  class GlobalUsernameVariable
    {
        public  string? UserName { get; set; }

    }
}
