using System;
using ComCryptographer;

using System.Security.Cryptography;

using System.Text;
using Microsoft.VisualBasic;

namespace Utility.Library
{
    public class clsEncryption
    {
 
        private const int KeySize = 16;
        private const string DEFAULTKEY = "0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0";
        private byte[] privateKey = new byte[16];
        public int PubKeySize = 0;

        public clsEncryption()
        {
            this.PubKeySize = 16;
            this.LoadDefaultKey();
        }

        public string funEncrypt(string inputText)
        {
            try
            {
                return new Cryptographer().EncryptValue(inputText, ref this.privateKey);
            }
            catch (Exception ex)
            {
                VspSupport.TraceError.TraceError.LogException(ex, nameof(funEncrypt));
            }
            return "";
        }

        public string EncryptAES(string inputText)
        {
            try
            {
                return new Cryptographer().EncryptValue(inputText, ref this.privateKey);
            }
            catch (Exception ex)
            {
                VspSupport.TraceError.TraceError.LogException(ex, nameof(EncryptAES));
            }
            return "";
        }

        public void WriteHashFile(string fileName, string hash) => new Cryptographer().WriteHashToFile(fileName, hash);

        public bool CompareHashFile(string hash1, string hash2) => hash1 == hash2;

        public string DecryptAES(string cipherText)
        {
            try
            {
                return new Cryptographer().DecryptValue(cipherText, ref this.privateKey);
            }
            catch (Exception ex)
            {
                VspSupport.TraceError.TraceError.LogException(ex, nameof(DecryptAES));
            }
            return "";
        }

       static bool    isEncryptionOn = true;
        public bool IsDbEncrypted(string cipherText, int rowCount)
        {
         
            if (rowCount > 0 && !bool.TryParse(VB6Decrypt(cipherText), out isEncryptionOn))
                return false;
            else return true;
        }
        internal static string VB6Decrypt(string cipherText)
        {



             string s = !string.IsNullOrEmpty(cipherText) && !string.IsNullOrEmpty(cipherText.Trim()) ? cipherText.Replace("\"", "").Replace("'", "") : throw new ArgumentException("Invalid cipher text string supplied", nameof(cipherText));
            int num = 32;
            int maxValue = (int)byte.MaxValue;
            char[] charArray = s.ToCharArray();
            for (int index = 0; index < cipherText.Length; ++index)
            {
                if (charArray[index] != ' ')
                    charArray[index] = char.ConvertFromUtf32(char.ConvertToUtf32(s, index) ^ num + index + 1 & maxValue).ToCharArray()[0];
            }
            return new string(charArray);
        }

        public string DecryptValue(string cipherText,string str)//= "49|89|73|180|117|21|192|147|70|154|131|138|226|128|227|113")
        {
            string dec = null;
            ICryptographer val = null;
            string text = null;
            try
            {
                if (isEncryptionOn)//Configuration.dbEncryptionEnabled)
                {
                 
                   



                   //string  str = "49|89|73|180|117|21|192|147|70|154|131|138|226|128|227|113";
                    byte[] numArray = new byte[16];
                    char[] chArray = new char[1] { '|' };
                    string[] strArray = str.Split(chArray);
                    for (int index = 0; index < numArray.Length; ++index)
                        numArray[index] = Convert.ToByte(strArray[index]);
                    //    ComCryptographer.Configuration.CipherKey = numArray;w

                    ICryptographer cryptographer = (ICryptographer)null;
                    cryptographer = CryptographyFactory.CreateInstance();
                     dec = cryptographer.DecryptValue(cipherText, numArray);
                    return dec;
                }

                return cipherText;
            }
            catch (Exception ex)
            {
                //EventLogHelper.WriteEventLogEntry(ex);
                throw ex;
            }
            finally
            {
                if (val != null)
                {
                    ((IDisposable)val).Dispose();
                    val = null;
                }
            }
        }

        public string EncryptValue(string cipherText,string str)
        {
            string enc = null;
            ICryptographer val = null;
            string text = null;
            try
            {
                if (isEncryptionOn)//Configuration.dbEncryptionEnabled)
                {
                    //string str = "49|89|73|180|117|21|192|147|70|154|131|138|226|128|227|113";
                    byte[] numArray = new byte[16];
                    char[] chArray = new char[1] { '|' };
                    string[] strArray = str.Split(chArray);
                    for (int index = 0; index < numArray.Length; ++index)
                        numArray[index] = Convert.ToByte(strArray[index]);
                    //    ComCryptographer.Configuration.CipherKey = numArray;w

                    ICryptographer cryptographer = (ICryptographer)null;
                    cryptographer = CryptographyFactory.CreateInstance();
                    enc = cryptographer.EncryptValue(cipherText, numArray);
                    return enc;
                }

                return cipherText;
            }
            catch (Exception ex)
            {
                //EventLogHelper.WriteEventLogEntry(ex);
                throw ex;
            }
            finally
            {
                if (val != null)
                {
                    ((IDisposable)val).Dispose();
                    val = null;
                }
            }
        }


        public string funDecrypt(string cipherText)
        {
            string str="";
            try
            {
                str = cipherText;
                //if (Strings.Len(cipherText) > 0)
                if (cipherText.Length > 0)
                {

                    str = new Cryptographer().DecryptValue(cipherText, ref this.privateKey);
                }
            }
            catch (Exception ex)
            {
                VspSupport.TraceError.TraceError.LogException(ex, nameof(funDecrypt));
            }
            return str;
        }

        public string GenerateSHA2Hash(string sourceText) => new Cryptographer().HashValue(sourceText);

        public string ReadHashFile(string sourceText) => new Cryptographer().ReadHashFromFile(sourceText);

        public string GenerateHashFile(string sourceLocation) => new Cryptographer().HashFileValue(sourceLocation);

        public void LoadPrivateKey(string sKey)
        {
            int[] key = this.StringToKey(sKey);
            for (int index = 0; index <= 15; ++index)
                this.privateKey[index] = (byte)key[index];
        }

        public void LoadDefaultKey()
        {
            for (int index = 0; index <= 15; ++index)
                this.privateKey[index] = (byte)46;
        }

        public int[] GenerateKey()
        {
            int[] key = new int[16];
            VBMath.Randomize();
            for (int index = 0; index <= 15; ++index)
                key[index] = Convert.ToInt32(VBMath.Rnd() * (float)byte.MaxValue);
            return key;
        }

        public string KeyToString(int[] iKey)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(iKey[0].ToString());
            for (int index = 1; index <= 15; ++index)
                stringBuilder.Append("|" + iKey[index].ToString());
            return stringBuilder.ToString();
        }

        public int[] StringToKey(string s)
        {
            int[] key = new int[16];
            string[] strArray = s.Split('|');
            for (int index = 0; index <= 15; ++index)
                key[index] = Convert.ToInt32(double.Parse(strArray[index]));
            return key;
        }

        public void ReLoadConfiguration()
        {
            for (int index = 0; index <= 15; ++index)
                this.privateKey[index] = (byte)55;
            for (int index = 0; index <= 15; ++index)
                this.privateKey[index] = (byte)46;
        }
    }
}
