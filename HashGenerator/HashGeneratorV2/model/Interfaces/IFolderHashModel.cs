using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashGeneratorV2.Model.Interfaces
{
    internal interface IFolderHashModel
    {
        string Name { get; }
        string baseFolder { get; }
        string relativePath { get; }

        List<IFileHashModel> files { get; }
        List<IFolderHashModel> childrenFolder { get; }

        void Init();
        void GetResults(Action<string> callback);
    }
}
