using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace CAC_EDMS
{
    public partial class viewDocuments : Form
    {
        private string link = "";
        public viewDocuments()
        {
            InitializeComponent();
        }

        private void viewDocuments_Load(object sender, EventArgs e)
        {

        }

        public void LoadDirectory(string Dir)
        {
            DirectoryInfo di = new DirectoryInfo(Dir);
            if (Directory.Exists(Dir))
            {
                //Setting ProgressBar Maximum Value  
                progressBar1.Maximum = Directory.GetFiles(Dir, "*.pdf", SearchOption.AllDirectories).Length + Directory.GetDirectories(Dir, "**", SearchOption.AllDirectories).Length;
                TreeNode tds = treeView1.Nodes.Add(di.Name);
                tds.Tag = di.FullName;
                tds.StateImageIndex = 0;
                LoadFiles(Dir, tds);
                LoadSubDirectories(Dir, tds);
            }
            else
            {
                MessageBox.Show("The " + entitySelect.SelectedItem.ToString() + " with Entity Number " + entityText.Text + " does not exist in our archives.", "Non Existing Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
                axAcroPDF1.src = "..";
                axAcroPDF1.Refresh();
            }

        }
        private void LoadSubDirectories(string dir, TreeNode td)
        {
            // Get all subdirectories  
            string[] subdirectoryEntries = Directory.GetDirectories(dir);
            // Loop through them to see if they have any other subdirectories  
            foreach (string subdirectory in subdirectoryEntries)
            {

                DirectoryInfo di = new DirectoryInfo(subdirectory);
                TreeNode tds = td.Nodes.Add(di.Name);
                tds.StateImageIndex = 0;
                tds.Tag = di.FullName;
                LoadFiles(subdirectory, tds);
                LoadSubDirectories(subdirectory, tds);
                UpdateProgress();

            }
        }
        private void LoadFiles(string dir, TreeNode td)
        {
            string[] Files = Directory.GetFiles(dir, "*.pdf");

            // Loop through them to see files  
            foreach (string file in Files)
            {
                FileInfo fi = new FileInfo(file);
                TreeNode tds = td.Nodes.Add(fi.Name);
                tds.Tag = fi.FullName;
                tds.StateImageIndex = 1;
                UpdateProgress();

            }
        }

        private void UpdateProgress()
        {
            if (progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value++;
                int percent = (int)(((double)progressBar1.Value / (double)progressBar1.Maximum) * 100);
                progressBar1.CreateGraphics().DrawString(percent.ToString() + "%", new Font("Arial", (float)8.25, FontStyle.Regular), Brushes.Black, new PointF(progressBar1.Width / 2 - 10, progressBar1.Height / 2 - 7));
                Application.DoEvents();
            }
        }

        private void treeView1_MouseMove(object sender, MouseEventArgs e)
        {
            // Get the node at the current mouse pointer location.  
            TreeNode theNode = this.treeView1.GetNodeAt(e.X, e.Y);
            // Set a ToolTip only if the mouse pointer is actually paused on a node.  
            if (theNode != null && theNode.Tag != null)
            {
                // Change the ToolTip only if the pointer moved to a new node.  
                if (theNode.Tag.ToString() != this.toolTip1.GetToolTip(this.treeView1))
                    this.toolTip1.SetToolTip(this.treeView1, theNode.Tag.ToString());

            }
            else     // Pointer is not over a node so clear the ToolTip.  
            {
                this.toolTip1.SetToolTip(this.treeView1, "");
            }
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            axAcroPDF1.src = e.Node.Tag.ToString();
            axAcroPDF1.Refresh();
        }

        private void SearchEntity_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(entityText.Text) || entitySelect.SelectedItem == null)
            {
                MessageBox.Show("Missing fields detetced. Please ensure you select an entity and enter the entity number", "Missing Field(s)", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (entitySelect.SelectedItem.ToString() == "Business Names")
                    link = @"C:\\Archives\BN\";
                if (entitySelect.SelectedItem.ToString() == "Limited Liability Company")
                    link = @"C:\\Archives\LLC\";
                if (entitySelect.SelectedItem.ToString() == "Incorporated Trustees")
                    link = @"C:\\Archives\\IT\\";
                link += entityText.Text;
                progressBar1.Value = 0;
                // Clear All Nodes if Already Exists
                treeView1.Nodes.Clear();
                toolTip1.ShowAlways = true;
                LoadDirectory(link);
            }
        }

        private void entityText_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (entitySelect.SelectedItem.ToString() != "Business Names" && (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')))
            {
                e.Handled = true;
            }
        }

        private void entitySelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(entitySelect.SelectedItem.ToString()))
            {
                entityText.Enabled = true;
            }
            else
            {
                entityText.Enabled = false;
            }
            entityText.Text = null;
        }
    }
}
