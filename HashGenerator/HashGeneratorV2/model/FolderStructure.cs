using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HashGeneratorV2.Model
{
    internal class FolderStructure
    {
        public string name { get; private set; }
        public List<FileStructure> files;
        public List<FolderStructure> childrenFolder;
        public FolderStructure(string Name)
        {
            this.name = Name;
            childrenFolder = new List<FolderStructure>();
            files = new List<FileStructure>();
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

