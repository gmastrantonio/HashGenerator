using System.Collections.Generic;

namespace HashGeneratorV2
{
    partial class Hash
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
            this.SuspendLayout();
            // 
            // txtbxFirstFolder
            // 
            this.txtbxFirstFolder.Location = new System.Drawing.Point(12, 27);
            this.txtbxFirstFolder.Name = "txtbxFirstFolder";
            this.txtbxFirstFolder.ReadOnly = true;
            this.txtbxFirstFolder.Size = new System.Drawing.Size(473, 20);
            this.txtbxFirstFolder.TabIndex = 0;
            this.txtbxFirstFolder.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtbx_MouseClick);
            // 
            // lblFirstFolder
            // 
            this.lblFirstFolder.AutoSize = true;
            this.lblFirstFolder.Location = new System.Drawing.Point(9, 9);
            this.lblFirstFolder.Name = "lblFirstFolder";
            this.lblFirstFolder.Size = new System.Drawing.Size(58, 13);
            this.lblFirstFolder.TabIndex = 1;
            this.lblFirstFolder.Text = "First Folder";
            // 
            // lblSecondFolder
            // 
            this.lblSecondFolder.AutoSize = true;
            this.lblSecondFolder.Location = new System.Drawing.Point(9, 52);
            this.lblSecondFolder.Name = "lblSecondFolder";
            this.lblSecondFolder.Size = new System.Drawing.Size(76, 13);
            this.lblSecondFolder.TabIndex = 3;
            this.lblSecondFolder.Text = "Second Folder";
            // 
            // txtbxSecondFolder
            // 
            this.txtbxSecondFolder.Location = new System.Drawing.Point(12, 70);
            this.txtbxSecondFolder.Name = "txtbxSecondFolder";
            this.txtbxSecondFolder.ReadOnly = true;
            this.txtbxSecondFolder.Size = new System.Drawing.Size(473, 20);
            this.txtbxSecondFolder.TabIndex = 2;
            this.txtbxSecondFolder.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtbx_MouseClick);
            // 
            // btnGenerateHash
            // 
            this.btnGenerateHash.Enabled = false;
            this.btnGenerateHash.Location = new System.Drawing.Point(491, 26);
            this.btnGenerateHash.Name = "btnGenerateHash";
            this.btnGenerateHash.Size = new System.Drawing.Size(91, 21);
            this.btnGenerateHash.TabIndex = 4;
            this.btnGenerateHash.Text = "Generate Hash";
            this.btnGenerateHash.UseVisualStyleBackColor = true;
            this.btnGenerateHash.Click += new System.EventHandler(this.btnGenerateHash_Click);
            // 
            // btnCompareHash
            // 
            this.btnCompareHash.Enabled = false;
            this.btnCompareHash.Location = new System.Drawing.Point(491, 70);
            this.btnCompareHash.Name = "btnCompareHash";
            this.btnCompareHash.Size = new System.Drawing.Size(91, 21);
            this.btnCompareHash.TabIndex = 5;
            this.btnCompareHash.Text = "Compare Hash";
            this.btnCompareHash.UseVisualStyleBackColor = true;
            this.btnCompareHash.Click += new System.EventHandler(this.btnCompareHash_Click);
            // 
            // Hash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1447, 685);
            this.Controls.Add(this.btnCompareHash);
            this.Controls.Add(this.btnGenerateHash);
            this.Controls.Add(this.lblSecondFolder);
            this.Controls.Add(this.txtbxSecondFolder);
            this.Controls.Add(this.lblFirstFolder);
            this.Controls.Add(this.txtbxFirstFolder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Hash";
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

    }
}