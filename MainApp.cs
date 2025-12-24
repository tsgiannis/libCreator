using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace libCreator
{
    public partial class MainApp : MaterialForm
    {
        private readonly MaterialSkinManager materialSkinManager;

        public MainApp()
        {
            InitializeComponent();
            
            this.Icon = Properties.Resources.AppLogo;

            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue800, Primary.Blue900,
                Primary.Blue500, Accent.Orange700,
                TextShade.WHITE);

            // LOAD HISTORY
            LoadSettings();
            listExtensions.KeyDown += List_KeyDown;
            listExcludedFolders.KeyDown += List_KeyDown;
        }

        private void LoadSettings()
        {
            var s = AppSettings.Load();
            txtSource.Text = s.SourcePath;
            txtDest.Text = s.DestPath;
            txtProject.Text = s.ProjectPath;
            chkCopyDest.Checked = s.CopyToDest;
            chkSaveTxt.Checked = s.SaveToTxt;

            // Trigger enabled state logic
            chkCopyDest_CheckedChanged(null, null);
        }

        private void SaveCurrentSettings()
        {
            var s = new AppSettings
            {
                SourcePath = txtSource.Text,
                DestPath = txtDest.Text,
                ProjectPath = txtProject.Text,
                CopyToDest = chkCopyDest.Checked,
                SaveToTxt = chkSaveTxt.Checked
            };
            AppSettings.Save(s);
        }

        // --- SECTION 1: SELECTION ---

        private void btnSelectSource_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK) txtSource.Text = fbd.SelectedPath;
            }
        }
        private void List_KeyDown(object sender, KeyEventArgs e)
        {
            if (sender is ListView list && e.KeyCode == Keys.Space)
            {
                // 1. Determine if we are toggling ON or OFF based on the first item
                if (list.SelectedItems.Count > 0)
                {
                    bool newState = !list.SelectedItems[0].Checked;

                    // 2. Apply to all selected items
                    foreach (ListViewItem item in list.SelectedItems)
                    {
                        item.Checked = newState;
                    }
                }
            }
            // Optional: Ctrl+A support
            if (sender is ListView lv && e.Control && e.KeyCode == Keys.A)
            {
                foreach (ListViewItem item in lv.Items) item.Selected = true;
            }
        }
        private void btnSelectProj_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "C# Project (*.csproj)|*.csproj";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtProject.Text = ofd.FileName;
                    CreateBackup(ofd.FileName);
                }
            }
        }

        private void CreateBackup(string path)
        {
            try
            {
                string bak = path + ".bak";
                File.Copy(path, bak, true);
                new MaterialSnackBar("Backup created: " + Path.GetFileName(bak), 3000).Show(this);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.Show("Backup failed: " + ex.Message, "Error");
            }
        }

        private void btnSelectDest_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK) txtDest.Text = fbd.SelectedPath;
            }
        }

        private void chkCopyDest_CheckedChanged(object sender, EventArgs e)
        {
            txtDest.Enabled = chkCopyDest.Checked;
            btnSelectDest.Enabled = chkCopyDest.Checked;
        }

        // --- SECTION 2: SCANNING ---

        private void btnScan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSource.Text)) return;

            listExtensions.Items.Clear();
            listExcludedFolders.Items.Clear();

            try
            {
                // 1. Extensions Scan
                var files = Directory.GetFiles(txtSource.Text, "*.*", SearchOption.AllDirectories);
                var groups = files.Select(f => Path.GetExtension(f).ToLower()).GroupBy(x => x);

                foreach (var g in groups)
                {
                    var item = new ListViewItem(string.IsNullOrEmpty(g.Key) ? "None" : g.Key);
                    item.SubItems.Add(g.Count().ToString());
                    listExtensions.Items.Add(item);
                }

                // 2. Folder Scan (Updated with Counts)
                var dirs = Directory.GetDirectories(txtSource.Text);
                foreach (var d in dirs)
                {
                    var dirInfo = new DirectoryInfo(d);

                    // Count files (recursive)
                    int count = 0;
                    try
                    {
                        count = Directory.GetFiles(d, "*.*", SearchOption.AllDirectories).Length;
                    }
                    catch { /* Permission errors ignored */ }

                    // Add to list
                    var item = new ListViewItem(dirInfo.Name);
                    item.SubItems.Add(count.ToString()); // Add count to 2nd column
                    listExcludedFolders.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.Show("Scan Error: " + ex.Message, "Error");
            }
        }

        // --- SECTION 3: PROCESSING (THE BIG LOGIC) ---

        private void btnProcess_Click(object sender, EventArgs e)
        {
            SaveCurrentSettings(); // AUTO-SAVE HISTORY

            // 1. Gather Lists
            var allowedExts = listExtensions.CheckedItems.Cast<ListViewItem>().Select(i => i.Text == "None" ? "" : i.Text).ToList();
            var excludedFolders = listExcludedFolders.CheckedItems.Cast<ListViewItem>().Select(i => i.Text.ToLower()).ToList();

            // 2. Scan Candidates
            var sourceFiles = Directory.GetFiles(txtSource.Text, "*.*", SearchOption.AllDirectories)
                .Where(f => !ShouldExclude(f, excludedFolders) && allowedExts.Contains(Path.GetExtension(f).ToLower()))
                .ToList();

            // 3. GENERATE CSPROJ TEXT (XML SCHEMA)
            GenerateCsprojSnippet(sourceFiles);

            // 4. COPY PROCESS
            if (chkCopyDest.Checked)
            {
                HandleSmartCopy(sourceFiles);
            }

            // 5. SAVE TEXT LIST
            if (chkSaveTxt.Checked)
            {
                File.WriteAllLines(Path.Combine(txtSource.Text, "processed_list.txt"), sourceFiles);
            }
        }

        private void GenerateCsprojSnippet(List<string> files)
        {
            // Try to load structure.xml, otherwise use default
            string template = "<Content Include=\"{Path}\">\n  <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>\n</Content>";
            string wrapTemplate = "<ItemGroup>\n{Body}\n</ItemGroup>";

            if (File.Exists("structure.xml")) template = File.ReadAllText("structure.xml");
            if (File.Exists("wrap_structure.xml")) wrapTemplate = File.ReadAllText("wrap_structure.xml");

            StringBuilder body = new StringBuilder();
            foreach (var file in files)
            {
                string val = template.Replace("{Path}", Path.GetFileName(file));
                val = val.Replace("{Name}", Path.GetFileNameWithoutExtension(file));
                body.AppendLine(val);
            }

            string result = wrapTemplate.Replace("{Body}", body.ToString());

            // UPDATE: Determine where to save based on the selected .csproj file
            string saveDir = txtSource.Text; // Default fallback
            if (!string.IsNullOrEmpty(txtProject.Text))
            {
                string projDir = Path.GetDirectoryName(txtProject.Text);
                if (Directory.Exists(projDir)) saveDir = projDir;
            }

            string snippetPath = Path.Combine(saveDir, "csproj_snippet.xml");
            File.WriteAllText(snippetPath, result);

            MaterialMessageBox.Show($"Snippet generated for .csproj!\nSaved to: {snippetPath}", "XML Generated");
        }

        private void HandleSmartCopy(List<string> sourceFiles)
        {
            Dictionary<string, string> conflicts = new Dictionary<string, string>();
            List<string> validOps = new List<string>();

            // Phase 1: Identify Conflicts
            foreach (var src in sourceFiles)
            {
                string fileName = Path.GetFileName(src);
                string dest = Path.Combine(txtDest.Text, fileName);

                // SAFETY CHECK: If we already flagged this filename, skip this duplicate instance
                // This prevents the crash when two different subfolders have the same file name.
                if (conflicts.ContainsKey(fileName) || validOps.Any(v => Path.GetFileName(v) == fileName))
                {
                    continue;
                }

                if (File.Exists(dest))
                {
                    var srcInfo = new FileInfo(src);
                    var destInfo = new FileInfo(dest);

                    // Logic: If size OR date differs significantly, it's a conflict
                    if (srcInfo.Length != destInfo.Length || Math.Abs((srcInfo.LastWriteTime - destInfo.LastWriteTime).TotalSeconds) > 2)
                    {
                        // FIX: Check if key exists before adding
                        if (!conflicts.ContainsKey(fileName))
                        {
                            conflicts.Add(fileName, $"Size: {srcInfo.Length} vs {destInfo.Length} | Date: {srcInfo.LastWriteTime}");
                        }
                    }
                    // Else: Identical file, implicit SKIP
                }
                else
                {
                    validOps.Add(src); // New file, safe to copy
                }
            }

            // Phase 2: Resolve Conflicts
            if (conflicts.Count > 0)
            {
                using (var form = new ConflictForm(conflicts))
                {
                    var result = form.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        // Add the user-selected overwrite files to the operations list
                        foreach (var conflictFile in form.FilesToOverwrite)
                        {
                            // Find full path back (first match)
                            var fullPath = sourceFiles.FirstOrDefault(f => Path.GetFileName(f) == conflictFile);
                            if (fullPath != null) validOps.Add(fullPath);
                        }
                    }
                }
            }

            // Phase 3: Execute Copy
            int count = 0;
            foreach (var src in validOps)
            {
                try
                {
                    string dest = Path.Combine(txtDest.Text, Path.GetFileName(src));
                    File.Copy(src, dest, true);
                    count++;
                }
                catch (Exception ex)
                {
                    // Skip individual file errors (like "File in use") so the whole process doesn't stop
                    Console.WriteLine($"Skipped {src}: {ex.Message}");
                }
            }

            new MaterialSnackBar($"Smart Copy Complete. Processed {count} files.", 3000).Show(this);
        }

        private void chkSaveTxt_CheckedChanged(object sender, EventArgs e)
        {
            // This simply saves the setting immediately when you toggle the box
            // It prevents the error you are seeing
            SaveCurrentSettings();
        }
        private bool ShouldExclude(string filePath, List<string> excludedNames)
        {
            if (excludedNames.Count == 0) return false;
            string dir = Path.GetDirectoryName(filePath).ToLower();
            var parts = dir.Split(Path.DirectorySeparatorChar);
            return parts.Any(p => excludedNames.Contains(p));
        }
    }
}