//using VUP.Common.Interfaces;
//using VUP.Security.Cryptography.Core;

namespace Utility.Library
{
    public static class CryptographyFactory
    {
        public static ICryptographer CreateInstance() => (ICryptographer)new CryptographyCore();
    }
}