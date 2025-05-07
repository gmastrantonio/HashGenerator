using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashGeneratorV2.Model.Interfaces
{
    internal interface IFileHashModel
    {
        string Name { get; }
        string baseFolder { get; }
        string relativePath { get; }

        string Fullname { get; }
        string Hash { get; }
        string Folder { get; }
    }
}
