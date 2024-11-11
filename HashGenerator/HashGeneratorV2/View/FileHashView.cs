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

namespace HashGeneratorV2
{
    public partial class FileHashView : Form
    {
        FileHashController hashManager;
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
                MessageBox.Show("Another elaboration is already in progress!");
            }
            else
            {
                if (Directory.Exists(txtbxFirstFolder.Text))
                {
                    hashManager.AllHashGeneratedEvent += OnAllHashGeneratedEvent;
                    hashManager.FileHashGeneratedEvent += Writetxtbx;
                    txtbxResult.Text = "";
                    Tuple<string,string> parameters = Tuple.Create(txtbxFirstFolder.Text, GetCheckedFilter());
                    bckgrndwrkHash.RunWorkerAsync(parameters);
                }
                else
                {
                    MessageBox.Show("The selected path" + txtbxFirstFolder.Text + " don't exist anymore!");
                }
            }

        }
        private void bckgrndwrkHash_DoWork(object sender, DoWorkEventArgs e)
        {
            hashManager.CalculateHash(((Tuple<string,string>)e.Argument).Item1, ((Tuple<string, string>)e.Argument).Item2);
        }

        private void btnCompareHash_Click(object sender, EventArgs e)
        {

        }

        private void OnAllHashGeneratedEvent(FolderHashModel folderStructure)
        {
            hashManager.AllHashGeneratedEvent -= OnAllHashGeneratedEvent;
            hashManager.FileHashGeneratedEvent -= Writetxtbx;
            MessageBox.Show("Hash Generation Completed!");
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
