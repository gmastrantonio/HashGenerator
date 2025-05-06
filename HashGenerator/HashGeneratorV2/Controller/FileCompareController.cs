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

           folderCompareResult = Compare(hashManager1.folderStructure, hashManager2.folderStructure);
            return folderCompareResult;
        }

        private IFolderHashModel Compare(IFolderHashModel folderStructure1, IFolderHashModel folderStructure2)
        {
            FolderHashModel differences = null;

            CompareFolders(folderStructure1, folderStructure2, ref differences);

            return differences;
        }

        private void CompareFolders(IFolderHashModel folderStructure1, IFolderHashModel folderStructure2, ref FolderHashModel differences)
        {
            foreach (var currentFolder in folderStructure1.childrenFolder)
            {
                var folderFound = folderStructure2.childrenFolder.FirstOrDefault(f => f.Name == currentFolder.Name);
                if (folderFound == null)
                {
                    if (differences == null)
                    {
                        differences = new FolderHashModel(currentFolder.Name);
                    }
                    differences.childrenFolder.Add(currentFolder);
                }
                else
                {
                    CompareFolders(currentFolder, folderFound, ref differences);
                }
            }
            CompareFiles(folderStructure1, folderStructure2, ref differences);
        }

        private void CompareFiles(IFolderHashModel folderStructure1, IFolderHashModel folderStructure2, ref FolderHashModel differences)
        {
            foreach (var currentFile in folderStructure1.files)
            {
                var fileFound = folderStructure2.files.FirstOrDefault(f => f.Name == currentFile.Name);
                if (fileFound == null)
                {
                    if (differences == null)
                    {
                        differences = new FolderHashModel(currentFile.Folder);
                    }
                    differences.files.Add(currentFile);
                }
                else
                {
                    if (currentFile.Hash != fileFound.Hash)
                    {
                        if (differences == null)
                        {
                            differences = new FolderHashModel(currentFile.Folder);
                        }
                        differences.files.Add(currentFile);
                    }
                }
            }

            foreach (var currentFile in folderStructure2.files)
            {
                var fileFound = folderStructure1.files.FirstOrDefault(f => f.Name == currentFile.Name);
                if (fileFound == null)
                {
                    differences.files.Add(currentFile);
                }
                else
                {
                    if (differences == null || ((currentFile.Hash != fileFound.Hash) && differences.files.FindAll(f => f.Name == fileFound.Name).Count < 1))
                    {
                        if (differences == null)
                        {
                            differences = new FolderHashModel(currentFile.Folder);
                        }
                        differences.files.Add(currentFile);
                    }
                }
            }
        }
    }
}
