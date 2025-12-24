namespace libCreator
{
    partial class ConflictForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listConflicts = new MaterialSkin.Controls.MaterialListView();
            this.colFile = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnOverwriteAll = new MaterialSkin.Controls.MaterialButton();
            this.btnSkipAll = new MaterialSkin.Controls.MaterialButton();
            this.btnApply = new MaterialSkin.Controls.MaterialButton();
            this.lblInfo = new MaterialSkin.Controls.MaterialLabel();
            this.SuspendLayout();
            // 
            // listConflicts
            // 
            this.listConflicts.AutoSizeTable = false;
            this.listConflicts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.listConflicts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listConflicts.CheckBoxes = true;
            this.listConflicts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFile,
            this.colStatus});
            this.listConflicts.Depth = 0;
            this.listConflicts.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.listConflicts.FullRowSelect = true;
            this.listConflicts.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listConflicts.HideSelection = false;
            this.listConflicts.Location = new System.Drawing.Point(12, 100);
            this.listConflicts.MouseLocation = new System.Drawing.Point(-1, -1);
            this.listConflicts.MouseState = MaterialSkin.MouseState.OUT;
            this.listConflicts.Name = "listConflicts";
            this.listConflicts.OwnerDraw = true;
            this.listConflicts.Size = new System.Drawing.Size(576, 250);
            this.listConflicts.TabIndex = 0;
            this.listConflicts.UseCompatibleStateImageBehavior = false;
            this.listConflicts.View = System.Windows.Forms.View.Details;
            // 
            // colFile
            // 
            this.colFile.Text = "Filename";
            this.colFile.Width = 350;
            // 
            // colStatus
            // 
            this.colStatus.Text = "Difference";
            this.colStatus.Width = 200;
            // 
            // btnOverwriteAll
            // 
            this.btnOverwriteAll.AutoSize = false;
            this.btnOverwriteAll.Depth = 0;
            this.btnOverwriteAll.HighEmphasis = true;
            this.btnOverwriteAll.Icon = null;
            this.btnOverwriteAll.Location = new System.Drawing.Point(12, 360);
            this.btnOverwriteAll.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnOverwriteAll.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnOverwriteAll.Name = "btnOverwriteAll";
            this.btnOverwriteAll.Size = new System.Drawing.Size(180, 36);
            this.btnOverwriteAll.TabIndex = 1;
            this.btnOverwriteAll.Text = "CHECK ALL (OVERWRITE)";
            this.btnOverwriteAll.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnOverwriteAll.UseAccentColor = false;
            this.btnOverwriteAll.UseVisualStyleBackColor = true;
            this.btnOverwriteAll.Click += new System.EventHandler(this.btnOverwriteAll_Click);
            // 
            // btnSkipAll
            // 
            this.btnSkipAll.AutoSize = false;
            this.btnSkipAll.Depth = 0;
            this.btnSkipAll.HighEmphasis = true;
            this.btnSkipAll.Icon = null;
            this.btnSkipAll.Location = new System.Drawing.Point(200, 360);
            this.btnSkipAll.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSkipAll.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSkipAll.Name = "btnSkipAll";
            this.btnSkipAll.Size = new System.Drawing.Size(180, 36);
            this.btnSkipAll.TabIndex = 2;
            this.btnSkipAll.Text = "UNCHECK ALL (SKIP)";
            this.btnSkipAll.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            this.btnSkipAll.UseAccentColor = false;
            this.btnSkipAll.UseVisualStyleBackColor = true;
            this.btnSkipAll.Click += new System.EventHandler(this.btnSkipAll_Click);
            // 
            // btnApply
            // 
            this.btnApply.AutoSize = false;
            this.btnApply.Depth = 0;
            this.btnApply.HighEmphasis = true;
            this.btnApply.Icon = null;
            this.btnApply.Location = new System.Drawing.Point(390, 360);
            this.btnApply.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnApply.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(198, 36);
            this.btnApply.TabIndex = 3;
            this.btnApply.Text = "APPLY SELECTION";
            this.btnApply.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnApply.UseAccentColor = true;
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Depth = 0;
            this.lblInfo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInfo.Location = new System.Drawing.Point(12, 75);
            this.lblInfo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(434, 19);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "The following files exist in destination but are different. \nCheck the ones you want to OVERWRITE.";
            // 
            // ConflictForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 420);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnSkipAll);
            this.Controls.Add(this.btnOverwriteAll);
            this.Controls.Add(this.listConflicts);
            this.Name = "ConflictForm";
            this.Text = "File Conflicts Found";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MaterialSkin.Controls.MaterialListView listConflicts;
        private System.Windows.Forms.ColumnHeader colFile;
        private System.Windows.Forms.ColumnHeader colStatus;
        private MaterialSkin.Controls.MaterialButton btnOverwriteAll;
        private MaterialSkin.Controls.MaterialButton btnSkipAll;
        private MaterialSkin.Controls.MaterialButton btnApply;
        private MaterialSkin.Controls.MaterialLabel lblInfo;
    }
}