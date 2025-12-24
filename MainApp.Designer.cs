namespace libCreator
{
    partial class MainApp
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cardConfig = new MaterialSkin.Controls.MaterialCard();
            this.chkSaveTxt = new MaterialSkin.Controls.MaterialCheckbox();
            this.chkCopyDest = new MaterialSkin.Controls.MaterialCheckbox();
            this.btnSelectDest = new MaterialSkin.Controls.MaterialButton();
            this.txtDest = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnSelectProj = new MaterialSkin.Controls.MaterialButton();
            this.txtProject = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnSelectSource = new MaterialSkin.Controls.MaterialButton();
            this.txtSource = new MaterialSkin.Controls.MaterialTextBox2();
            this.lblConfig = new MaterialSkin.Controls.MaterialLabel();
            this.cardScan = new MaterialSkin.Controls.MaterialCard();
            this.lblExclude = new MaterialSkin.Controls.MaterialLabel();
            this.lblInclude = new MaterialSkin.Controls.MaterialLabel();
            this.listExcludedFolders = new MaterialSkin.Controls.MaterialListView();
            this.colFolder = new System.Windows.Forms.ColumnHeader();
            this.colFolderCount = new System.Windows.Forms.ColumnHeader();
            this.colFolder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listExtensions = new MaterialSkin.Controls.MaterialListView();
            this.colExt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnScan = new MaterialSkin.Controls.MaterialButton();
            this.btnProcess = new MaterialSkin.Controls.MaterialButton();
            this.cardConfig.SuspendLayout();
            this.cardScan.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardConfig
            // 
            this.cardConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardConfig.Controls.Add(this.chkSaveTxt);
            this.cardConfig.Controls.Add(this.chkCopyDest);
            this.cardConfig.Controls.Add(this.btnSelectDest);
            this.cardConfig.Controls.Add(this.txtDest);
            this.cardConfig.Controls.Add(this.btnSelectProj);
            this.cardConfig.Controls.Add(this.txtProject);
            this.cardConfig.Controls.Add(this.btnSelectSource);
            this.cardConfig.Controls.Add(this.txtSource);
            this.cardConfig.Controls.Add(this.lblConfig);
            this.cardConfig.Depth = 0;
            this.cardConfig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cardConfig.Location = new System.Drawing.Point(17, 78);
            this.cardConfig.Margin = new System.Windows.Forms.Padding(14);
            this.cardConfig.MouseState = MaterialSkin.MouseState.HOVER;
            this.cardConfig.Name = "cardConfig";
            this.cardConfig.Padding = new System.Windows.Forms.Padding(14);
            this.cardConfig.Size = new System.Drawing.Size(766, 260);
            this.cardConfig.TabIndex = 0;
            // 
            // chkSaveTxt
            // 
            this.chkSaveTxt.AutoSize = true;
            this.chkSaveTxt.Depth = 0;
            this.chkSaveTxt.Location = new System.Drawing.Point(350, 150);
            this.chkSaveTxt.Margin = new System.Windows.Forms.Padding(0);
            this.chkSaveTxt.MouseLocation = new System.Drawing.Point(-1, -1);
            this.chkSaveTxt.MouseState = MaterialSkin.MouseState.HOVER;
            this.chkSaveTxt.Name = "chkSaveTxt";
            this.chkSaveTxt.ReadOnly = false;
            this.chkSaveTxt.Ripple = true;
            this.chkSaveTxt.Size = new System.Drawing.Size(165, 37);
            this.chkSaveTxt.TabIndex = 8;
            this.chkSaveTxt.Text = "Save list to .txt file";
            this.chkSaveTxt.UseVisualStyleBackColor = true;
            this.chkSaveTxt.CheckedChanged += new System.EventHandler(this.chkSaveTxt_CheckedChanged);
            // 
            // chkCopyDest
            // 
            this.chkCopyDest.AutoSize = true;
            this.chkCopyDest.Checked = true;
            this.chkCopyDest.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCopyDest.Depth = 0;
            this.chkCopyDest.Location = new System.Drawing.Point(17, 150);
            this.chkCopyDest.Margin = new System.Windows.Forms.Padding(0);
            this.chkCopyDest.MouseLocation = new System.Drawing.Point(-1, -1);
            this.chkCopyDest.MouseState = MaterialSkin.MouseState.HOVER;
            this.chkCopyDest.Name = "chkCopyDest";
            this.chkCopyDest.ReadOnly = false;
            this.chkCopyDest.Ripple = true;
            this.chkCopyDest.Size = new System.Drawing.Size(222, 37);
            this.chkCopyDest.TabIndex = 7;
            this.chkCopyDest.Text = "Copy to Destination Folder";
            this.chkCopyDest.UseVisualStyleBackColor = true;
            this.chkCopyDest.CheckedChanged += new System.EventHandler(this.chkCopyDest_CheckedChanged);
            // 
            // btnSelectDest
            // 
            this.btnSelectDest.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSelectDest.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSelectDest.Depth = 0;
            this.btnSelectDest.HighEmphasis = true;
            this.btnSelectDest.Icon = null;
            this.btnSelectDest.Location = new System.Drawing.Point(665, 203);
            this.btnSelectDest.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSelectDest.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSelectDest.Name = "btnSelectDest";
            this.btnSelectDest.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSelectDest.Size = new System.Drawing.Size(80, 36);
            this.btnSelectDest.TabIndex = 6;
            this.btnSelectDest.Text = "BROWSE";
            this.btnSelectDest.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnSelectDest.UseAccentColor = false;
            this.btnSelectDest.UseVisualStyleBackColor = true;
            this.btnSelectDest.Click += new System.EventHandler(this.btnSelectDest_Click);
            // 
            // txtDest
            // 
            this.txtDest.AnimateReadOnly = false;
            this.txtDest.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtDest.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtDest.Depth = 0;
            this.txtDest.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtDest.HideSelection = true;
            this.txtDest.Hint = "3. Destination Folder";
            this.txtDest.LeadingIcon = null;
            this.txtDest.Location = new System.Drawing.Point(17, 197);
            this.txtDest.MaxLength = 32767;
            this.txtDest.MouseState = MaterialSkin.MouseState.OUT;
            this.txtDest.Name = "txtDest";
            this.txtDest.PasswordChar = '\0';
            this.txtDest.PrefixSuffixText = null;
            this.txtDest.ReadOnly = true;
            this.txtDest.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDest.SelectedText = "";
            this.txtDest.SelectionLength = 0;
            this.txtDest.SelectionStart = 0;
            this.txtDest.ShortcutsEnabled = true;
            this.txtDest.Size = new System.Drawing.Size(640, 48);
            this.txtDest.TabIndex = 5;
            this.txtDest.TabStop = false;
            this.txtDest.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtDest.TrailingIcon = null;
            this.txtDest.UseSystemPasswordChar = false;
            // 
            // btnSelectProj
            // 
            this.btnSelectProj.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSelectProj.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSelectProj.Depth = 0;
            this.btnSelectProj.HighEmphasis = true;
            this.btnSelectProj.Icon = null;
            this.btnSelectProj.Location = new System.Drawing.Point(665, 101);
            this.btnSelectProj.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSelectProj.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSelectProj.Name = "btnSelectProj";
            this.btnSelectProj.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSelectProj.Size = new System.Drawing.Size(80, 36);
            this.btnSelectProj.TabIndex = 4;
            this.btnSelectProj.Text = "BROWSE";
            this.btnSelectProj.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnSelectProj.UseAccentColor = false;
            this.btnSelectProj.UseVisualStyleBackColor = true;
            this.btnSelectProj.Click += new System.EventHandler(this.btnSelectProj_Click);
            // 
            // txtProject
            // 
            this.txtProject.AnimateReadOnly = false;
            this.txtProject.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtProject.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtProject.Depth = 0;
            this.txtProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtProject.HideSelection = true;
            this.txtProject.Hint = "2. Project File (.csproj)";
            this.txtProject.LeadingIcon = null;
            this.txtProject.Location = new System.Drawing.Point(17, 95);
            this.txtProject.MaxLength = 32767;
            this.txtProject.MouseState = MaterialSkin.MouseState.OUT;
            this.txtProject.Name = "txtProject";
            this.txtProject.PasswordChar = '\0';
            this.txtProject.PrefixSuffixText = null;
            this.txtProject.ReadOnly = true;
            this.txtProject.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtProject.SelectedText = "";
            this.txtProject.SelectionLength = 0;
            this.txtProject.SelectionStart = 0;
            this.txtProject.ShortcutsEnabled = true;
            this.txtProject.Size = new System.Drawing.Size(640, 48);
            this.txtProject.TabIndex = 3;
            this.txtProject.TabStop = false;
            this.txtProject.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtProject.TrailingIcon = null;
            this.txtProject.UseSystemPasswordChar = false;
            // 
            // btnSelectSource
            // 
            this.btnSelectSource.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSelectSource.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSelectSource.Depth = 0;
            this.btnSelectSource.HighEmphasis = true;
            this.btnSelectSource.Icon = null;
            this.btnSelectSource.Location = new System.Drawing.Point(665, 47);
            this.btnSelectSource.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSelectSource.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSelectSource.Name = "btnSelectSource";
            this.btnSelectSource.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSelectSource.Size = new System.Drawing.Size(80, 36);
            this.btnSelectSource.TabIndex = 2;
            this.btnSelectSource.Text = "BROWSE";
            this.btnSelectSource.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnSelectSource.UseAccentColor = false;
            this.btnSelectSource.UseVisualStyleBackColor = true;
            this.btnSelectSource.Click += new System.EventHandler(this.btnSelectSource_Click);
            // 
            // txtSource
            // 
            this.txtSource.AnimateReadOnly = false;
            this.txtSource.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtSource.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtSource.Depth = 0;
            this.txtSource.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtSource.HideSelection = true;
            this.txtSource.Hint = "1. Source Folder";
            this.txtSource.LeadingIcon = null;
            this.txtSource.Location = new System.Drawing.Point(17, 41);
            this.txtSource.MaxLength = 32767;
            this.txtSource.MouseState = MaterialSkin.MouseState.OUT;
            this.txtSource.Name = "txtSource";
            this.txtSource.PasswordChar = '\0';
            this.txtSource.PrefixSuffixText = null;
            this.txtSource.ReadOnly = true;
            this.txtSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSource.SelectedText = "";
            this.txtSource.SelectionLength = 0;
            this.txtSource.SelectionStart = 0;
            this.txtSource.ShortcutsEnabled = true;
            this.txtSource.Size = new System.Drawing.Size(640, 48);
            this.txtSource.TabIndex = 1;
            this.txtSource.TabStop = false;
            this.txtSource.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSource.TrailingIcon = null;
            this.txtSource.UseSystemPasswordChar = false;
            // 
            // lblConfig
            // 
            this.lblConfig.AutoSize = true;
            this.lblConfig.Depth = 0;
            this.lblConfig.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblConfig.Location = new System.Drawing.Point(14, 14);
            this.lblConfig.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblConfig.Name = "lblConfig";
            this.lblConfig.Size = new System.Drawing.Size(98, 19);
            this.lblConfig.TabIndex = 0;
            this.lblConfig.Text = "Configuration";
            // 
            // cardScan
            // 
            this.cardScan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cardScan.Controls.Add(this.lblExclude);
            this.cardScan.Controls.Add(this.lblInclude);
            this.cardScan.Controls.Add(this.listExcludedFolders);
            this.cardScan.Controls.Add(this.listExtensions);
            this.cardScan.Controls.Add(this.btnScan);
            this.cardScan.Depth = 0;
            this.cardScan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cardScan.Location = new System.Drawing.Point(17, 350);
            this.cardScan.Margin = new System.Windows.Forms.Padding(14);
            this.cardScan.MouseState = MaterialSkin.MouseState.HOVER;
            this.cardScan.Name = "cardScan";
            this.cardScan.Padding = new System.Windows.Forms.Padding(14);
            this.cardScan.Size = new System.Drawing.Size(766, 300);
            this.cardScan.TabIndex = 1;
            // 
            // lblExclude
            // 
            // 
            // lblExclude
            // 
            this.lblExclude.AutoSize = true;
            this.lblExclude.Depth = 0;
            this.lblExclude.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblExclude.Location = new System.Drawing.Point(395, 68);
            this.lblExclude.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblExclude.Name = "lblExclude";
            this.lblExclude.Size = new System.Drawing.Size(300, 19); // UPDATE WIDTH
            this.lblExclude.TabIndex = 4;
            this.lblExclude.Text = "Exclude Folders (Hold SHIFT/CTRL):"; // UPDATE TEXT

            // 
            // lblInclude
            // 
            this.lblInclude.AutoSize = true;
            this.lblInclude.Depth = 0;
            this.lblInclude.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInclude.Location = new System.Drawing.Point(17, 68);
            this.lblInclude.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblInclude.Name = "lblInclude";
            this.lblInclude.Size = new System.Drawing.Size(300, 19); // UPDATE WIDTH
            this.lblInclude.TabIndex = 3;
            this.lblInclude.Text = "Include Extensions (Hold SHIFT/CTRL):"; // UPDATE TEXT
                                                                            // 

            // listExcludedFolders
            // 
            this.listExcludedFolders.AutoSizeTable = false;
            this.listExcludedFolders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.listExcludedFolders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listExcludedFolders.CheckBoxes = true;
            // UPDATE: Added colFolderCount here
            this.listExcludedFolders.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
this.colFolder,
this.colFolderCount});
            this.listExcludedFolders.Depth = 0;
            this.listExcludedFolders.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.listExcludedFolders.FullRowSelect = true;
            this.listExcludedFolders.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listExcludedFolders.HideSelection = false;
            this.listExcludedFolders.Location = new System.Drawing.Point(395, 90);
            this.listExcludedFolders.MinimumSize = new System.Drawing.Size(200, 100);
            this.listExcludedFolders.MouseLocation = new System.Drawing.Point(-1, -1);
            this.listExcludedFolders.MouseState = MaterialSkin.MouseState.OUT;
            this.listExcludedFolders.Name = "listExcludedFolders";
            this.listExcludedFolders.OwnerDraw = true;
            this.listExcludedFolders.Size = new System.Drawing.Size(350, 193);
            this.listExcludedFolders.TabIndex = 2;
            this.listExcludedFolders.UseCompatibleStateImageBehavior = false;
            this.listExcludedFolders.View = System.Windows.Forms.View.Details;
            this.listExcludedFolders.MultiSelect = true;

            // 
            // colFolder
            // 
            this.colFolder.Text = "Folder Name";
            this.colFolder.Width = 240; // UPDATE: Adjusted width

            // 
            // colFolderCount (NEW)
            // 
            
            this.colFolderCount.Text = "Files";
            this.colFolderCount.Width = 90;

            // 
            // listExtensions
            // 
            this.listExtensions.AutoSizeTable = false;
            this.listExtensions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.listExtensions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listExtensions.CheckBoxes = true;
            this.listExtensions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colExt,
                this.colCount});
            this.listExtensions.Depth = 0;
            this.listExtensions.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.listExtensions.FullRowSelect = true;
            this.listExtensions.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listExtensions.HideSelection = false;
            this.listExtensions.Location = new System.Drawing.Point(17, 90);
            this.listExtensions.MinimumSize = new System.Drawing.Size(200, 100);
            this.listExtensions.MouseLocation = new System.Drawing.Point(-1, -1);
            this.listExtensions.MouseState = MaterialSkin.MouseState.OUT;
            this.listExtensions.Name = "listExtensions";
            this.listExtensions.OwnerDraw = true;
            this.listExtensions.Size = new System.Drawing.Size(350, 193);
            this.listExtensions.TabIndex = 1;
            this.listExtensions.UseCompatibleStateImageBehavior = false;
            this.listExtensions.View = System.Windows.Forms.View.Details;
            this.listExtensions.MultiSelect = true; // <--- ADDED THIS
            // 
            // colExt
            // 
            this.colExt.Text = "Extension";
            this.colExt.Width = 150;
            // 
            // colCount
            // 
            this.colCount.Text = "Count";
            this.colCount.Width = 100;
            // 
            // btnScan
            // 
            this.btnScan.AutoSize = false;
            this.btnScan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnScan.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnScan.Depth = 0;
            this.btnScan.HighEmphasis = true;
            this.btnScan.Icon = null;
            this.btnScan.Location = new System.Drawing.Point(17, 20);
            this.btnScan.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnScan.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnScan.Name = "btnScan";
            this.btnScan.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnScan.Size = new System.Drawing.Size(728, 36);
            this.btnScan.TabIndex = 0;
            this.btnScan.Text = "SCAN SOURCE FOLDER";
            this.btnScan.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnScan.UseAccentColor = true;
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.AutoSize = false;
            this.btnProcess.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnProcess.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Dense;
            this.btnProcess.Depth = 0;
            this.btnProcess.HighEmphasis = true;
            this.btnProcess.Icon = null;
            this.btnProcess.Location = new System.Drawing.Point(17, 660);
            this.btnProcess.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnProcess.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnProcess.Size = new System.Drawing.Size(766, 45);
            this.btnProcess.TabIndex = 2;
            this.btnProcess.Text = "PROCESS SELECTED FILES";
            this.btnProcess.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnProcess.UseAccentColor = false;
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // MainApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(800, 720);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.cardScan);
            this.Controls.Add(this.cardConfig);
            this.Name = "MainApp";
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "libCreator";
            this.cardConfig.ResumeLayout(false);
            this.cardConfig.PerformLayout();
            this.cardScan.ResumeLayout(false);
            this.cardScan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialCard cardConfig;
        private MaterialSkin.Controls.MaterialLabel lblConfig;
        private MaterialSkin.Controls.MaterialTextBox2 txtSource;
        private MaterialSkin.Controls.MaterialButton btnSelectSource;
        private MaterialSkin.Controls.MaterialButton btnSelectProj;
        private MaterialSkin.Controls.MaterialTextBox2 txtProject;
        private MaterialSkin.Controls.MaterialButton btnSelectDest;
        private MaterialSkin.Controls.MaterialTextBox2 txtDest;
        private MaterialSkin.Controls.MaterialCheckbox chkCopyDest;
        private MaterialSkin.Controls.MaterialCheckbox chkSaveTxt;
        private MaterialSkin.Controls.MaterialCard cardScan;
        private MaterialSkin.Controls.MaterialButton btnScan;
        private MaterialSkin.Controls.MaterialListView listExtensions;
        private System.Windows.Forms.ColumnHeader colExt;
        private System.Windows.Forms.ColumnHeader colCount;
        private MaterialSkin.Controls.MaterialListView listExcludedFolders;
        private System.Windows.Forms.ColumnHeader colFolder;
        private MaterialSkin.Controls.MaterialLabel lblInclude;
        private MaterialSkin.Controls.MaterialLabel lblExclude;
        private MaterialSkin.Controls.MaterialButton btnProcess;
        
        private System.Windows.Forms.ColumnHeader colFolderCount;
    }
}