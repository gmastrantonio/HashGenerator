using HashGeneratorV2.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using TextBox = System.Windows.Forms.TextBox;
using HashGeneratorV2.Model;
using HashGeneratorV2.Model.Interfaces;

namespace HashGeneratorV2
{
    public partial class FileHashView : Form
    {
        FileHashController hashManager;
        IFolderHashModel folderHashModel;
        IFolderHashModel folderHashModelCompare;
        public FileHashView()
        {
            InitializeComponent();
            hashManager = new FileHashController();
        }
        private void txtbx_MouseClick(object sender, MouseEventArgs e)
        {
            ((TextBox)sender).Text = FolderSelectorController.SelectFolder();
            btnGenerateHash.Enabled = !String.IsNullOrEmpty(txtbxFirstFolder.Text);
            btnCompareHash.Enabled = !String.IsNullOrEmpty(txtbxFirstFolder.Text) && !String.IsNullOrEmpty(txtbxSecondFolder.Text); 
        }

        private void btnGenerateHash_Click(object sender, EventArgs e)
        {
            if (bckgrndwrkHash.IsBusy)
            {
                MessageBox.Show("Another task already in progress!");
            }
            else if (Directory.Exists(txtbxFirstFolder.Text))
            {
                txtbxResult.Text = "";
                Tuple<string, string> parameters = Tuple.Create(txtbxFirstFolder.Text, GetCheckedFilter());
                bckgrndwrkHash.RunWorkerAsync(parameters);
            }
            else
            {
                MessageBox.Show("The selected path" + txtbxFirstFolder.Text + " don't exist!");
            }

        }
        private void bckgrndwrkHash_DoWork(object sender, DoWorkEventArgs e)
        {
            folderHashModel = hashManager.CalculateHash(((Tuple<string,string>)e.Argument).Item1, ((Tuple<string, string>)e.Argument).Item2).Result;
            folderHashModel.GetResults(Writetxtbx);
            MessageBox.Show("Hash generation completed!");
        }

        private void btnCompareHash_Click(object sender, EventArgs e)
        {

        }
        private void Writetxtbx(string text)
        {
            if (txtbxResult.InvokeRequired)
            {
                txtbxResult.Invoke(new Action(() => txtbxResult.AppendText(text)));
            }
            else
            {
                txtbxResult.AppendText(text);
            }
        }


        private string GetCheckedFilter()
        {                    
            return (chcklstbxFilterFile.CheckedItems.Count > 0) ? "^.*\\.(" + @String.Join("|",chcklstbxFilterFile.CheckedItems.Cast<string>().ToList())+")$" : @"[^\\\/]+\.[^\\\/]+$";
        }
    }
}
