using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace libCreator
{
    public partial class ConflictForm : MaterialForm
    {
        // Public property to retrieve the user's choices
        public List<string> FilesToOverwrite { get; private set; } = new List<string>();

        public ConflictForm(Dictionary<string, string> conflicts)
        {
            InitializeComponent();

            // Initialize MaterialSkin Manager to ensure the popup is themed
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

            // Populate the ListView with conflict data
            foreach (var kvp in conflicts)
            {
                var item = new ListViewItem(kvp.Key); // Filename
                item.SubItems.Add(kvp.Value);         // Difference description
                listConflicts.Items.Add(item);
            }
        }

        private void btnOverwriteAll_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listConflicts.Items) item.Checked = true;
        }

        private void btnSkipAll_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listConflicts.Items) item.Checked = false;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            FilesToOverwrite.Clear();
            foreach (ListViewItem item in listConflicts.CheckedItems)
            {
                FilesToOverwrite.Add(item.Text);
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}