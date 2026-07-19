using System;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using Application = System.Windows.Forms.Application;

namespace CAC_EDMS
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
        }

        private void necBN__Click(object sender, EventArgs e)
        {
            // Get the actual screen resolution
            int actualWidth = Screen.PrimaryScreen.Bounds.Width;
            int actualHeight = Screen.PrimaryScreen.Bounds.Height;

            // Define the base resolution your form was originally designed for
            int baseWidth = 1920;   // Adjust if you designed at a different resolution
            int baseHeight = 1080;

            // Compute scale factors
            float xScale = (float)actualWidth / baseWidth;
            float yScale = (float)actualHeight / baseHeight;

            // Create and show the form
            necBN bnNewEnt = new necBN();
            bnNewEnt.MdiParent = this;
            bnNewEnt.ShowInTaskbar = false;
            bnNewEnt.Dock = DockStyle.Fill;

            // Apply scaling after the form loads
            bnNewEnt.Load += (s, ev) =>
            {
                ScaleAllControls(bnNewEnt, xScale, yScale);
            };

            bnNewEnt.Show();
        }
        private void necLLC_Click(object sender, EventArgs e)
        {
            // Get the actual screen resolution
            int actualWidth = Screen.PrimaryScreen.Bounds.Width;
            int actualHeight = Screen.PrimaryScreen.Bounds.Height;

            // Define the base resolution your form was originally designed for
            int baseWidth = 1920;   // Adjust if you designed at a different resolution
            int baseHeight = 1080;

            // Compute scale factors
            float xScale = (float)actualWidth / baseWidth;
            float yScale = (float)actualHeight / baseHeight;

            // Create and show the form
            necLLC LLCNewEnt = new necLLC();
            LLCNewEnt.MdiParent = this;
            LLCNewEnt.ShowInTaskbar = false;
            LLCNewEnt.Dock = DockStyle.Fill;

            // Apply scaling after the form loads
            LLCNewEnt.Load += (s, ev) =>
            {
                ScaleAllControls(LLCNewEnt, xScale, yScale);
            };

            LLCNewEnt.Show();
        }
        private void necIT_Click(object sender, EventArgs e)
        {
            // Get the actual screen resolution
            int actualWidth = Screen.PrimaryScreen.Bounds.Width;
            int actualHeight = Screen.PrimaryScreen.Bounds.Height;

            // Define the base resolution your form was originally designed for
            int baseWidth = 1920;   // Adjust if you designed at a different resolution
            int baseHeight = 1080;

            // Compute scale factors
            float xScale = (float)actualWidth / baseWidth;
            float yScale = (float)actualHeight / baseHeight;

            // Create and show the form
            necIT ITNewEnt = new necIT();
            ITNewEnt.MdiParent = this;
            ITNewEnt.ShowInTaskbar = false;
            ITNewEnt.Dock = DockStyle.Fill;

            // Apply scaling after the form loads
            ITNewEnt.Load += (s, ev) =>
            {
                ScaleAllControls(ITNewEnt, xScale, yScale);
            };

            ITNewEnt.Show();
        }

        private void ScaleAllControls(Control parent, float xScale, float yScale)
        {
            foreach (Control control in parent.Controls)
            {
                control.Left = (int)(control.Left * xScale);
                control.Top = (int)(control.Top * yScale);
                control.Width = (int)(control.Width * xScale);
                control.Height = (int)(control.Height * yScale);

                if (control.HasChildren)
                {
                    ScaleAllControls(control, xScale, yScale);
                }
            }
        }

        //This handles tab issues
        private void mainForm_MdiChildActivate(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild == null)
                tabControl.Visible = false;
            // If no any child form, hide tabControl 
            else
            {
                this.ActiveMdiChild.WindowState = FormWindowState.Maximized;
                // Child form always maximized 

                // If child form is new and no has tabPage, 
                // create new tabPage 
                if (this.ActiveMdiChild.Tag == null)
                {
                    // Add a tabPage to tabControl with child 
                    // form caption 
                    TabPage tp = new TabPage(this.ActiveMdiChild.Text);
                    tp.Tag = this.ActiveMdiChild;
                    tp.Parent = tabControl;
                    tabControl.SelectedTab = tp;
                    this.ActiveMdiChild.Tag = tp;
                    this.ActiveMdiChild.FormClosed += new FormClosedEventHandler(ActiveMdiChild_FormClosed);
                }

                if (!tabControl.Visible) tabControl.Visible = true;

            }
        }

        private void ActiveMdiChild_FormClosed(object sender, FormClosedEventArgs e)
        {
            ((sender as Form).Tag as TabPage).Dispose();
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((tabControl.SelectedTab != null) && (tabControl.SelectedTab.Tag != null))
                (tabControl.SelectedTab.Tag as Form).Select();
        }

        //This actually makes the icon in sub tab to disappear
        private void mainMenu_ItemAdded(object sender, ToolStripItemEventArgs e)
        {
            if (e.Item.Text == "")
            {
                e.Item.Visible = false;
            }
        }

        //this puts x on the tab
        private void tabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            try
            {
                var tabPage = this.tabControl.TabPages[e.Index];
                var tabRect = this.tabControl.GetTabRect(e.Index);
                tabRect.Inflate(-2, -2);
                var closeImage = new Bitmap(Application.StartupPath.Replace("\\bin\\Debug", "") + "\\Images\\Close.jpg");
                e.Graphics.DrawImage(closeImage, (tabRect.Right - closeImage.Width), tabRect.Top + (tabRect.Height - closeImage.Height) / 2);
                TextRenderer.DrawText(e.Graphics, tabPage.Text, tabPage.Font, tabRect, tabPage.ForeColor, TextFormatFlags.Left);
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        private void mainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void viewUploadedDocuments_Click(object sender, EventArgs e)
        {
            // Screen resolution
            float screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            float screenHeight = Screen.PrimaryScreen.WorkingArea.Height;

            // Base resolution used in design (adjust as needed)
            float baseWidth = 1920f;
            float baseHeight = 1080f;

            float xScale = screenWidth / baseWidth;
            float yScale = screenHeight / baseHeight;

            viewDocuments vDcos = new viewDocuments();
            vDcos.MdiParent = this;
            vDcos.ShowInTaskbar = false;
            vDcos.Dock = DockStyle.Fill;

            // Scale contents once form is loaded
            vDcos.Load += (s, ev) =>
            {
                // Disable WinForms auto-scaling
                vDcos.AutoScaleMode = AutoScaleMode.None;

                // Optional: set scaled size
                vDcos.Width = (int)(vDcos.Width * xScale);
                vDcos.Height = (int)(vDcos.Height * yScale);

                // Reset anchors
                foreach (Control ctrl in vDcos.Controls)
                {
                    ctrl.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                }

                // Scale controls except buttons
                ScaleAllControls(vDcos, xScale, yScale);
            };

            vDcos.Show();
        }

        private void addNewUser_Click(object sender, EventArgs e)
        {
            newUser nU = new newUser();
            nU.ShowInTaskbar = false;
            nU.ShowDialog();
        }

        private void mainForm_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel3.Text = "Current User: " + Program.user_full_name;
        }

        private void activitiesStatisticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Activities act = new Activities();
            act.MdiParent = this;
            act.ShowInTaskbar = false;
            act.Dock = DockStyle.Fill;
            act.Show();
        }
    }
}
