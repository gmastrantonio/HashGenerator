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
        public IFolderHashModel folderCompareResult { get; private set; }


        public async Task<IFolderHashModel> CompareHashFolder(string path1, string path2, string searchpattern)
        {
            hashManager1 = new FileHashController();
            hashManager2 = new FileHashController();

            await Task.WhenAll(hashManager1.CalculateHash(path1, searchpattern), hashManager2.CalculateHash(path2, searchpattern));

           folderCompareResult = FindDifferencesOnSecondFolder(hashManager1.folderStructure, hashManager2.folderStructure);
            return folderCompareResult;
        }

        private IFolderHashModel FindDifferencesOnSecondFolder(IFolderHashModel folderStructure1, IFolderHashModel folderStructure2)
        {
            FolderHashModel differences = null;

            SearchFoldersDifference(folderStructure1, folderStructure2, ref differences);

            return differences;
        }
        /// <summary>
        /// Search the differences between two folder structures
        /// </summary>
        /// <param name="folderStructure1">Old folder</param>
        /// <param name="folderStructure2">New folder</param>
        /// <param name="differences">Result Folder</param>
        private void SearchFoldersDifference(IFolderHashModel folderStructure1, IFolderHashModel folderStructure2, ref FolderHashModel differences)
        {
            SearchFilesDifferences(folderStructure1, folderStructure2, ref differences);
            foreach (var currentFolder in folderStructure2.childrenFolder)
            {
                var folderFound = folderStructure1.childrenFolder.FirstOrDefault(f => f.relativePath == currentFolder.relativePath);
                if (folderFound == null)
                {
                    if (differences == null)
                    {
                        differences = new FolderHashModel(currentFolder.Name,currentFolder.baseFolder);
                    }
                    differences.childrenFolder.Add(currentFolder);
                }
                else
                {
                    SearchFoldersDifference(currentFolder, folderFound, ref differences);
                }
            }
        }
        /// <summary>
        /// Search the differences between the files of two folder structures
        /// </summary>
        /// <param name="folderStructure1">Old Folder</param>
        /// <param name="folderStructure2">New Folder</param>
        /// <param name="differences">Result Folder</param>
        private void SearchFilesDifferences(IFolderHashModel folderStructure1, IFolderHashModel folderStructure2, ref FolderHashModel differences)
        {
            foreach (var currentFile in folderStructure2.files)
            {
                var fileFound = folderStructure1.files.FirstOrDefault(f => f.relativePath == currentFile.relativePath);
                if (fileFound == null)
                {
                    if (differences == null)
                    {
                        differences = new FolderHashModel(currentFile.Folder,currentFile.baseFolder);
                    }
                    differences.files.Add(currentFile);
                }
                else
                {
                    if (currentFile.Hash != fileFound.Hash)
                    {
                        if (differences == null)
                        {
                            differences = new FolderHashModel(currentFile.Folder,currentFile.baseFolder);
                        }
                        differences.files.Add(currentFile);
                    }
                }
            }
        }
    }
}
