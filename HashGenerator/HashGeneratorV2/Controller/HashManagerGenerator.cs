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
using HashGeneratorV2.Model;

namespace HashGeneratorV2.Controller
{
    class HashManagerGenerator
    {
        public delegate void AllHashGenerated(FolderStructure folderStructure);
        public event AllHashGenerated AllHashGeneratedEvent;
        public delegate void FileHashGenerated(string text);
        public event FileHashGenerated FileHashGeneratedEvent;
        List<Task> tasksPool;
        Regex regexSearchPattern;
        FolderStructure folderStructure;
        async public void CalculateHash(string path, string searchpattern)
        {
            tasksPool = new List<Task>();
            regexSearchPattern = new Regex(searchpattern, RegexOptions.IgnoreCase);
            folderStructure = new FolderStructure(path);
            tasksPool.Add(HashPath());
            await Task.WhenAll(tasksPool);
            tasksPool.Add(GetAllDetailsTask(folderStructure));
            await Task.WhenAll(tasksPool);
            AllHashGeneratedEvent(folderStructure);
        }

        public Task HashPath()
        {
            getSubElements(folderStructure);
            return Task.CompletedTask;
        }
        private void getSubElements(FolderStructure currentFolder)
        {
            //String[] listpath = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly); EnumerateFiles is faster
            //get all folders
            IEnumerable<string> directoryspath = getFolders(currentFolder.name);
            foreach (string directory in directoryspath)
            {
                currentFolder.childrenFolder.Add(new FolderStructure(directory));
                tasksPool.Add(elaborateFiles(currentFolder.childrenFolder.Last()));
                getSubElements(currentFolder.childrenFolder.Last());
            }
        }
        private Task elaborateFiles(FolderStructure currentFolder)
        {
            //get all files filtered
            IEnumerable<string> filesList = Directory.EnumerateFiles(currentFolder.name);
            foreach (string fileFullName in filesList)
            {
                currentFolder.files.Add(new FileStructure(fileFullName));
            }

            return Task.CompletedTask;
        }

        private Task GetAllDetailsTask(FolderStructure folderStructure)
        {
            GetAllDetail(folderStructure);
            return Task.CompletedTask;
        }

        private void GetAllDetail(FolderStructure folderStructure)
        {
            string text = string.Empty;
            foreach (var file in folderStructure.files)
            {
                text += file.Fullname+"       Hash:"+file.hash + "\n"; 
            }
            FileHashGeneratedEvent(text);
            foreach (var currentFolder in folderStructure.childrenFolder)
            {
                GetAllDetail(currentFolder);
            }
        }

        private IEnumerable<string> getFiles(string folder)
        {
            IEnumerable<string> files = new List<string>();
            try
            {
                files = Directory.EnumerateFiles(folder)
                            .Where(f => regexSearchPattern.IsMatch(f));
            }
            catch (Exception e)
            {
                if (files.Count() == 0)
                {
                    files.Concat(new string[] { e.Message });
                }
            }
            return files;
        }

        private IEnumerable<string> getFolders(string folder)
        {
            IEnumerable<string> folders = new List<string>();
            try
            {
                folders = Directory.EnumerateDirectories(folder);
            }
            catch { }
            return folders;
        }
    }
}
    
