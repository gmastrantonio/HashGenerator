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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using TextBox = System.Windows.Forms.TextBox;

namespace HashGeneratorV2
{
    public partial class Hash : Form
    {
        public Hash()
        {
            InitializeComponent();
        }
        private void txtbx_MouseClick(object sender, MouseEventArgs e)
        {
            ((TextBox)sender).Text = FolderSelector.SelectFolder();
            if (!string.IsNullOrEmpty(txtbxFirstFolder.Text))
            {
                btnGenerateHash.Enabled = true;
                if (!string.IsNullOrEmpty(txtbxSecondFolder.Text))
                {
                    btnCompareHash.Enabled = true;

                }
            }
        }

        private void btnGenerateHash_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(txtbxFirstFolder.Text))
            {
                //generate hash
            }else
            {
                MessageBox.Show("The selected path" + txtbxFirstFolder.Text + " don't exist anymore!");
            }
        }

        private void btnCompareHash_Click(object sender, EventArgs e)
        {

        }


    }
}
