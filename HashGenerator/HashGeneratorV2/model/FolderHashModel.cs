using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HashGeneratorV2.Model.Interfaces;
using System.IO;
namespace HashGeneratorV2.Model
{
    internal class FolderHashModel : IFolderHashModel
    {
        public string Name { get; private set; }
        public string baseFolder { get; private set; }
        public string relativePath { get; private set; }

        public List<IFileHashModel> files { get; set; }
        public List<IFolderHashModel> childrenFolder { get; set; }

        const string DEFAULT_SEARCH = @"[^\\\/]+\.[^\\\/]+$";
        private Regex regexSearchPattern { 
            get =>  _elabRegexSearchPattern; 
            set {   _elabRegexSearchPattern = value;
                    _rawRegexSearchPattern = value.ToString();
            } 
        }
        private string _rawRegexSearchPattern = DEFAULT_SEARCH;
        private Regex _elabRegexSearchPattern = new Regex(DEFAULT_SEARCH, RegexOptions.IgnoreCase);

        List<Task> tasksPool;
        public FolderHashModel(string name, string baseFolder, string regexSearchPattern = DEFAULT_SEARCH)
        {
            Name = name;
            this.baseFolder = baseFolder;
            this.relativePath = name.Substring(baseFolder.Length);
            this.regexSearchPattern = new Regex(regexSearchPattern, RegexOptions.IgnoreCase);
            childrenFolder = new List<IFolderHashModel>();
            files = new List<IFileHashModel>();
            tasksPool = new List<Task>();
        }
        public FolderHashModel() { }
        public void Init()
        {
            tasksPool.Add(elaborateFiles(this));
            getSubElements(this);
        }

        private void getSubElements(IFolderHashModel currentFolder)
        {
            //String[] listpath = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly); EnumerateFiles is faster
            //get all folders
            IEnumerable<string> directoryspath = getFolders(currentFolder.Name);
            foreach (string directory in directoryspath)
            {
                currentFolder.childrenFolder.Add(new FolderHashModel(directory,this.baseFolder, _rawRegexSearchPattern));
                tasksPool.Add(elaborateFiles(currentFolder.childrenFolder.Last()));
                getSubElements(currentFolder.childrenFolder.Last());
            }
        }
        private Task elaborateFiles(IFolderHashModel currentFolder)
        {
            //get all files filtered
            IEnumerable<string> filesList = getFiles(currentFolder.Name);
            foreach (string fileFullName in filesList)
            {
                currentFolder.files.Add(new FileHashModel(fileFullName,this.baseFolder));
            }

            return Task.CompletedTask;
        }

        public void GetResults(Action<string> callback)
        {
            GetResults(this, callback);
        }

        private void GetResults(IFolderHashModel folderStructure, Action<string> callback)
        {
            string text = string.Empty;
            foreach (var file in folderStructure.files)
            {
                 callback(file.Fullname + "       Hash:" + file.Hash + "\n");
            }
            foreach (var currentFolder in folderStructure.childrenFolder)
            {
                GetResults(currentFolder, callback);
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


