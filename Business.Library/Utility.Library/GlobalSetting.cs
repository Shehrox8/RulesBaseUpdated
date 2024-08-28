using System;
using System.Collections.Generic;
using System.Text;

namespace Utility.Library
{
    public class GlobalSetting
    {
        public static readonly Lazy<GlobalSetting> Instance = new Lazy<GlobalSetting>(() => new GlobalSetting());

        public GlobalSetting()
        {

            // I am called once during the applications lifetime
        }

        public string Global(string name)
        {
            return $"Hello {name}!";
        }
    }
}
