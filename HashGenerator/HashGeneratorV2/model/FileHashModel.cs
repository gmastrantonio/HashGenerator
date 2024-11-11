using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace HashGeneratorV2.Model
{
    internal class FileHashModel
    {
        public string name { get; set; }
        public string Fullname { get; set; }
        public string hash { get; set; }
        public string folder { get; set; }
        public FileHashModel(string name)
        {
            if (File.Exists(name)){
                this.name = Path.GetFileName(name);
                this.Fullname = name;
                this.folder = Path.GetDirectoryName(name);
                this.hash = generateHash(this.Fullname);
            }
            else
            {
                this.name = Path.GetFileName(name);
                this.Fullname = name;
                this.folder = Path.GetDirectoryName(name);
                this.hash = "!!Error generating hash!!";
            }
        }

            private string generateHash(string currentPath)
        {
            string hashString = String.Empty;
            try
            {
                byte[] hash = CalculateSHA256(System.IO.File.ReadAllBytes(currentPath));
                hashString = ByteArrayToString(hash);
            }
            catch (Exception ex)
            {
                hashString = ex.Message;
            }
            return hashString;
        }

        private byte[] CalculateSHA256(byte[] input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(input);
            }
        }

        private string ByteArrayToString(byte[] array)
        {
            StringBuilder builder = new StringBuilder();
            foreach (byte b in array)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
