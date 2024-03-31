using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using static System.Net.WebRequestMethods;
using System.Security.Cryptography;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

namespace HashGeneratorV2.Controller
{
     class HashManager
    {
        public delegate void AllHashGenerated();
        public event AllHashGenerated AllHashGeneratedEvent;
        public delegate void HashGenerated(string path, string hash);
        public event HashGenerated HashGeneratedEvent;
        delegate int HashGeneratedDelegate(string path, string hash);
        List<Task> tasksPool;
        Regex regexSearchPattern;

        async public void CalculateHash(string path, string searchpattern)
        {
            tasksPool = new List<Task>();
            regexSearchPattern = new Regex(searchpattern, RegexOptions.IgnoreCase);
            tasksPool.Add(HashPath(path));

            await Task.WhenAll(tasksPool);
            AllHashGeneratedEvent();
        }

        async public Task HashPath(string path)
        {
            //String[] listpath = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly); EnumerateFiles is faster
            List<string> listpath = Directory.EnumerateFiles(path)
            .Where(f => regexSearchPattern.IsMatch(f))
            .ToList();
            String[] directorypath = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);           

            foreach (string directory in directorypath)
            {
                tasksPool.Add(HashPath(directory));
            }
            foreach (String actualPath in listpath)
            {
                byte[] hash = CalculateSHA256(System.IO.File.ReadAllBytes(actualPath));
                string hashString = ByteArrayToString(hash);
                HashGeneratedEvent(actualPath, hashString);
            }                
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
