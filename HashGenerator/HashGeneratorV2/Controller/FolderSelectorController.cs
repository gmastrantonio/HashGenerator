using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashGeneratorV2.Controller
{
    public static class FolderSelectorController
    {
        public static string SelectFolder()
        {
            string path = string.Empty;
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.SelectedPath = @"C:\"; 
                DialogResult result = folderBrowserDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    path = folderBrowserDialog.SelectedPath;
                }
            }
            return path;
        }

    }
}
