using System;

namespace Utility.Library
{
    public interface ICryptographer : IDisposable
    {
        string DecryptValue(string cipherText, byte[] cipherKey);

        string EncryptValue(string sourceText, byte[] cipherKey);

        byte[] GetKey(int length);

        string GenerateSHA2Hash(string sourceText);

        byte[] GenerateSHA2HashFromFile(string fileLocation);
    }
}