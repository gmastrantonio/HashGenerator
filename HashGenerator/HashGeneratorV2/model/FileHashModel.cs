using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using HashGeneratorV2.Model.Interfaces;

namespace HashGeneratorV2.Model
{
    internal class FileHashModel: IFileHashModel
    {
        private string _name;
        public string Name { get => _name; }
        public string baseFolder { get; set; }
        public string relativePath { get; set; }

        private string _fullName;
        public string Fullname { get => _fullName; }

        private string _folder;
        public string Folder { get => _folder; }

        private string _hash;
        public string Hash { get => _hash; }

        public FileHashModel(string fullName, string baseFolder)
        {
            _name = Path.GetFileName(fullName);
            this.baseFolder = baseFolder;
            relativePath = fullName.Substring(baseFolder.Length);
            _fullName = fullName;
            _folder = Path.GetDirectoryName(fullName);
            if (File.Exists(fullName))
            {
                _hash = generateHash(this.Fullname);
            }
            else
            {
                _hash = "!!Error generating hash!!";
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
