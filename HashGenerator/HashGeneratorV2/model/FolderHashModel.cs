using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HashGeneratorV2.Model
{
    internal class FolderHashModel
    {
        public string name { get; private set; }
        public List<FileHashModel> files;
        public List<FolderHashModel> childrenFolder;
        public FolderHashModel(string Name)
        {
            this.name = Name;
            childrenFolder = new List<FolderHashModel>();
            files = new List<FileHashModel>();
        }

        public string getFolderDetailsStr()
        {
            string folderDetailsStr = string.Empty;
            foreach (var item in childrenFolder)
            {
                folderDetailsStr += name + item.name + "\n";
            }
            foreach (var item in files)
            {
                folderDetailsStr += name + item.name+"\n";
            }
            return folderDetailsStr;
        }
    }
}

