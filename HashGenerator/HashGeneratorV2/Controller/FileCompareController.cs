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

            await Task.WhenAll(hashManager1.CalculateHash(path1, searchpattern), hashManager2.CalculateHash(path1, searchpattern));

           folderCompareResult = Compare(hashManager1.folderStructure, hashManager2.folderStructure);
            return folderCompareResult;
        }

        private IFolderHashModel Compare(IFolderHashModel folderStructure1, IFolderHashModel folderStructure2)
        {
            FolderHashModel differences = new FolderHashModel();

            CompareFolders(folderStructure1, folderStructure2, differences);

            return differences;
        }

        private void CompareFolders(IFolderHashModel folder1, IFolderHashModel folder2, IFolderHashModel differences)
        {
            // Compare files in the current folder
            var fileDifferences = folder1.files
                .Where(f1 => !folder2.files.Any(f2 => f2.Name == f1.Name && f2.Hash == f1.Hash))
                .ToList();

            differences.files.AddRange(fileDifferences);

            // Compare subfolders
            foreach (var subFolder1 in folder1.childrenFolder)
            {
                var subFolder2 = folder2.childrenFolder.FirstOrDefault(f => f.Name == subFolder1.Name);
                if (subFolder2 != null)
                {
                    var subFolderDifferences = new FolderHashModel(subFolder1.Name);
                    

                    CompareFolders(subFolder1, subFolder2, subFolderDifferences);

                    if (subFolderDifferences.files.Any() || subFolderDifferences.childrenFolder.Any())
                    {
                        differences.childrenFolder.Add(subFolderDifferences);
                    }
                }
                else
                {
                    differences.childrenFolder.Add(subFolder1);
                }
            }

            // Add folders that are in folder2 but not in folder1
            foreach (var subFolder2 in folder2.childrenFolder)
            {
                if (!folder1.childrenFolder.Any(f => f.Name == subFolder2.Name))
                {
                    differences.childrenFolder.Add(subFolder2);
                }
            }
        }
    }
}
