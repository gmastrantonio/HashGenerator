using System.Collections.Generic;

namespace HashGeneratorV2
{
    partial class FileHashView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtbxFirstFolder = new System.Windows.Forms.TextBox();
            this.lblFirstFolder = new System.Windows.Forms.Label();
            this.lblSecondFolder = new System.Windows.Forms.Label();
            this.txtbxSecondFolder = new System.Windows.Forms.TextBox();
            this.btnGenerateHash = new System.Windows.Forms.Button();
            this.btnCompareHash = new System.Windows.Forms.Button();
            this.txtbxResult = new System.Windows.Forms.RichTextBox();
            this.bckgrndwrkHash = new System.ComponentModel.BackgroundWorker();
            this.chcklstbxFilterFile = new System.Windows.Forms.CheckedListBox();
            this.lblSelectExtension = new System.Windows.Forms.Label();
            this.bckgrndwrkCompare = new System.ComponentModel.BackgroundWorker();
            this.SuspendLayout();
            // 
            // txtbxFirstFolder
            // 
            this.txtbxFirstFolder.Location = new System.Drawing.Point(16, 33);
            this.txtbxFirstFolder.Margin = new System.Windows.Forms.Padding(4);
            this.txtbxFirstFolder.Name = "txtbxFirstFolder";
            this.txtbxFirstFolder.ReadOnly = true;
            this.txtbxFirstFolder.Size = new System.Drawing.Size(629, 20);
            this.txtbxFirstFolder.TabIndex = 0;
            this.txtbxFirstFolder.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtbx_MouseClick);
            // 
            // lblFirstFolder
            // 
            this.lblFirstFolder.AutoSize = true;
            this.lblFirstFolder.Location = new System.Drawing.Point(12, 11);
            this.lblFirstFolder.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFirstFolder.Name = "lblFirstFolder";
            this.lblFirstFolder.Size = new System.Drawing.Size(58, 13);
            this.lblFirstFolder.TabIndex = 1;
            this.lblFirstFolder.Text = "First Folder";
            // 
            // lblSecondFolder
            // 
            this.lblSecondFolder.AutoSize = true;
            this.lblSecondFolder.Location = new System.Drawing.Point(12, 64);
            this.lblSecondFolder.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSecondFolder.Name = "lblSecondFolder";
            this.lblSecondFolder.Size = new System.Drawing.Size(76, 13);
            this.lblSecondFolder.TabIndex = 3;
            this.lblSecondFolder.Text = "Second Folder";
            // 
            // txtbxSecondFolder
            // 
            this.txtbxSecondFolder.Location = new System.Drawing.Point(16, 86);
            this.txtbxSecondFolder.Margin = new System.Windows.Forms.Padding(4);
            this.txtbxSecondFolder.Name = "txtbxSecondFolder";
            this.txtbxSecondFolder.ReadOnly = true;
            this.txtbxSecondFolder.Size = new System.Drawing.Size(629, 20);
            this.txtbxSecondFolder.TabIndex = 2;
            this.txtbxSecondFolder.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtbx_MouseClick);
            // 
            // btnGenerateHash
            // 
            this.btnGenerateHash.Enabled = false;
            this.btnGenerateHash.Location = new System.Drawing.Point(655, 32);
            this.btnGenerateHash.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerateHash.Name = "btnGenerateHash";
            this.btnGenerateHash.Size = new System.Drawing.Size(121, 26);
            this.btnGenerateHash.TabIndex = 4;
            this.btnGenerateHash.Text = "Generate Hash";
            this.btnGenerateHash.UseVisualStyleBackColor = true;
            this.btnGenerateHash.Click += new System.EventHandler(this.btnGenerateHash_Click);
            // 
            // btnCompareHash
            // 
            this.btnCompareHash.Enabled = false;
            this.btnCompareHash.Location = new System.Drawing.Point(655, 86);
            this.btnCompareHash.Margin = new System.Windows.Forms.Padding(4);
            this.btnCompareHash.Name = "btnCompareHash";
            this.btnCompareHash.Size = new System.Drawing.Size(121, 26);
            this.btnCompareHash.TabIndex = 5;
            this.btnCompareHash.Text = "Compare Hash";
            this.btnCompareHash.UseVisualStyleBackColor = true;
            this.btnCompareHash.Click += new System.EventHandler(this.btnCompareHash_Click);
            // 
            // txtbxResult
            // 
            this.txtbxResult.Location = new System.Drawing.Point(784, 32);
            this.txtbxResult.Margin = new System.Windows.Forms.Padding(4);
            this.txtbxResult.Name = "txtbxResult";
            this.txtbxResult.ReadOnly = true;
            this.txtbxResult.Size = new System.Drawing.Size(1128, 795);
            this.txtbxResult.TabIndex = 6;
            this.txtbxResult.Text = "";
            // 
            // bckgrndwrkHash
            // 
            this.bckgrndwrkHash.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bckgrndwrkHash_DoWork);
            // 
            // chcklstbxFilterFile
            // 
            this.chcklstbxFilterFile.FormattingEnabled = true;
            this.chcklstbxFilterFile.Items.AddRange(new object[] {
            "exe",
            "bat",
            "cmd",
            "dll"});
            this.chcklstbxFilterFile.Location = new System.Drawing.Point(16, 134);
            this.chcklstbxFilterFile.Margin = new System.Windows.Forms.Padding(4);
            this.chcklstbxFilterFile.Name = "chcklstbxFilterFile";
            this.chcklstbxFilterFile.Size = new System.Drawing.Size(70, 64);
            this.chcklstbxFilterFile.TabIndex = 7;
            // 
            // lblSelectExtension
            // 
            this.lblSelectExtension.AutoSize = true;
            this.lblSelectExtension.Location = new System.Drawing.Point(16, 114);
            this.lblSelectExtension.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectExtension.Name = "lblSelectExtension";
            this.lblSelectExtension.Size = new System.Drawing.Size(86, 13);
            this.lblSelectExtension.TabIndex = 8;
            this.lblSelectExtension.Text = "Select Extension";
            // 
            // bckgrndwrkCompare
            // 
            this.bckgrndwrkCompare.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bckgrndwrkCompare_DoWork);
            // 
            // FileHashView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1924, 843);
            this.Controls.Add(this.lblSelectExtension);
            this.Controls.Add(this.chcklstbxFilterFile);
            this.Controls.Add(this.txtbxResult);
            this.Controls.Add(this.btnCompareHash);
            this.Controls.Add(this.btnGenerateHash);
            this.Controls.Add(this.lblSecondFolder);
            this.Controls.Add(this.txtbxSecondFolder);
            this.Controls.Add(this.lblFirstFolder);
            this.Controls.Add(this.txtbxFirstFolder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FileHashView";
            this.Text = "Hash";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtbxFirstFolder;
        private System.Windows.Forms.Label lblFirstFolder;
        private System.Windows.Forms.Label lblSecondFolder;
        private System.Windows.Forms.TextBox txtbxSecondFolder;
        private System.Windows.Forms.Button btnGenerateHash;
        private System.Windows.Forms.Button btnCompareHash;
        private System.Windows.Forms.RichTextBox txtbxResult;
        private System.ComponentModel.BackgroundWorker bckgrndwrkHash;
        private System.Windows.Forms.CheckedListBox chcklstbxFilterFile;
        private System.Windows.Forms.Label lblSelectExtension;
        private System.ComponentModel.BackgroundWorker bckgrndwrkCompare;
    }
}