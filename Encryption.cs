using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager
{
    internal static class Encryption
    {
        private static readonly string _originalCharset =    "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";
        private static readonly string _alternativeCharset = "[m&|P>4{Ho'YlL-7<\"xJc1#y8+n%3)Eb$esA\\TWp@5u.2zI_`i(*t,k}qv^j!gGRC9?K=aQwMDhd/B:0N~rSfF;U]6ZOVX";
        public static string Encrypt(string input)
        {
            var encrypted = new StringBuilder();
            foreach (char c in input)
            {
                int index = _originalCharset.IndexOf(c);
                encrypted.Append(_alternativeCharset[index]);
            }
            return encrypted.ToString();
        }
        public static string Decrypt(string input)
        {
            var decrypted = new StringBuilder();
            foreach (char c in input)
            {
                int index = _alternativeCharset.IndexOf(c);
                decrypted.Append(_originalCharset[index]);
            }
            return decrypted.ToString();
        }
    }
}
