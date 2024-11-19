using System.Threading.Tasks;
using HashGeneratorV2.Model.Interfaces;
using HashGeneratorV2.Model;

namespace HashGeneratorV2.Controller
{
    class FileHashController
    {
        IFolderHashModel folderStructure;
        public async Task<IFolderHashModel> CalculateHash(string path, string searchpattern)
        {
            folderStructure = new FolderHashModel(path, searchpattern);
            await Hash();
            return folderStructure;
        }

        public Task Hash()
        {
            folderStructure.Init();
            return Task.CompletedTask;
        }
    }
}
    
