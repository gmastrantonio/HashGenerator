using HashGeneratorV2.Model.Interfaces;
using HashGeneratorV2.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HashGeneratorV2.Controller
{
    internal class FileCompareController
    {
        FileHashController hashManager1;
        FileHashController hashManager2;
        public IFolderHashModel compareResult { get; private set; }

        public async Task<IFolderHashModel> CompareHashFolder(string path1, string path2, string searchpattern)
        {
            hashManager1 = new FileHashController();
            hashManager2 = new FileHashController();
            compareResult = null;
            await Task.WhenAll(hashManager1.CalculateHash(path1, searchpattern), hashManager2.CalculateHash(path2, searchpattern));
            SearchFoldersDifference(hashManager1.folderStructure, hashManager2.folderStructure);

            return compareResult;
        }

        /// <summary>
        /// Search the differences between two folder structures
        /// </summary>
        /// <param name="oldFolderStructure">Old folder</param>
        /// <param name="newFolderStructure">New folder</param>
        private void SearchFoldersDifference(IFolderHashModel oldFolderStructure, IFolderHashModel newFolderStructure)
        {
            SearchFilesDifferences(oldFolderStructure, newFolderStructure);
            foreach (var currentFolder in newFolderStructure.childrenFolder)
            {
                var folderFound = oldFolderStructure.childrenFolder.FirstOrDefault(f => f.relativePath == currentFolder.relativePath);
                if (folderFound == null)
                    AddFolder(currentFolder);
                else
                    SearchFoldersDifference(currentFolder, folderFound);
            }
        }
        /// <summary>
        /// Search the differences between the files of two folder structures
        /// </summary>
        /// <param name="oldFolderStructure">Old Folder</param>
        /// <param name="newFolderStructure">New Folder</param>
        private void SearchFilesDifferences(IFolderHashModel oldFolderStructure, IFolderHashModel newFolderStructure)
        {
            foreach (var currentFile in newFolderStructure.files)
            {
                var fileFound = oldFolderStructure.files.FirstOrDefault(f => f.relativePath == currentFile.relativePath);
                if (fileFound == null)
                    AddFile(currentFile);
                else if (currentFile.Hash != fileFound.Hash)
                    AddFile(currentFile);
            }
        }

        private void AddFile(IFileHashModel currentFile)
        {
            if (compareResult == null)
                compareResult = new FolderHashModel(currentFile.Folder, currentFile.baseFolder);

            compareResult.files.Add(currentFile);
        }

        private void AddFolder(IFolderHashModel currentFolder)
        {
            if (compareResult == null)
                compareResult = new FolderHashModel(currentFolder.Name, currentFolder.baseFolder);

            compareResult.childrenFolder.Add(currentFolder);
        }
    }
}
