using System.Threading.Tasks;
using HashGeneratorV2.Model.Interfaces;
using HashGeneratorV2.Model;

namespace HashGeneratorV2.Controller
{
    class FileHashController
    {
        public IFolderHashModel folderStructure { get; private set; }
        /// <summary>
        /// Calculate the hash of the folder
        /// </summary>
        /// <param name="path">Path from where generate the hash</param>
        /// <param name="searchpattern">Pattern the select specific files extension</param>
        /// <returns>Return IFolderHashModel which contains the folder structure and hash of each file</returns>
        public async Task<IFolderHashModel> CalculateHash(string path, string searchpattern)
        {
            folderStructure = new FolderHashModel(path,path, searchpattern);
            await Hash();
            return folderStructure;
        }
        /// <summary>
        /// Calculate the hash of the folder
        /// </summary>
        /// <returns>Inform when execution is complete</returns>
        public Task Hash()
        {
            folderStructure.Init();
            return Task.CompletedTask;
        }
    }
}
    
