
namespace CAC_EDMS
{
    partial class mainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainForm));
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.necBN_ = new System.Windows.Forms.ToolStripMenuItem();
            this.necLLC = new System.Windows.Forms.ToolStripMenuItem();
            this.necIT = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.entityInformationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.businessNamesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.companiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.incorporatedTrusteesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.manageEntitysUploadedDocumentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.businessNamesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.companiesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.incorporatedTrusteesToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewUploadedDocuments = new System.Windows.Forms.ToolStripMenuItem();
            this.activitiesStatisticsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userManagementToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewUser = new System.Windows.Forms.ToolStripMenuItem();
            this.editUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutCACEDMSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.mainMenu.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.mainMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.activitiesStatisticsToolStripMenuItem,
            this.userManagementToolStripMenuItem,
            this.settingsToolStripMenuItem1,
            this.helpToolStripMenuItem});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Padding = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.mainMenu.Size = new System.Drawing.Size(1202, 36);
            this.mainMenu.TabIndex = 1;
            this.mainMenu.Text = "menuStrip1";
            this.mainMenu.ItemAdded += new System.Windows.Forms.ToolStripItemEventHandler(this.mainMenu_ItemAdded);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(54, 30);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.necBN_,
            this.necLLC,
            this.necIT});
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(265, 34);
            this.newToolStripMenuItem.Text = "New Entity Capture";
            // 
            // necBN_
            // 
            this.necBN_.Name = "necBN_";
            this.necBN_.Size = new System.Drawing.Size(285, 34);
            this.necBN_.Text = "Business Names";
            this.necBN_.Click += new System.EventHandler(this.necBN__Click);
            // 
            // necLLC
            // 
            this.necLLC.Name = "necLLC";
            this.necLLC.Size = new System.Drawing.Size(285, 34);
            this.necLLC.Text = "Companies";
            this.necLLC.Click += new System.EventHandler(this.necLLC_Click);
            // 
            // necIT
            // 
            this.necIT.Name = "necIT";
            this.necIT.Size = new System.Drawing.Size(285, 34);
            this.necIT.Text = "Incorporated Trustees";
            this.necIT.Click += new System.EventHandler(this.necIT_Click);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.entityInformationToolStripMenuItem,
            this.manageEntitysUploadedDocumentsToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(58, 30);
            this.settingsToolStripMenuItem.Text = "Edit";
            // 
            // entityInformationToolStripMenuItem
            // 
            this.entityInformationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.businessNamesToolStripMenuItem,
            this.companiesToolStripMenuItem,
            this.incorporatedTrusteesToolStripMenuItem1});
            this.entityInformationToolStripMenuItem.Name = "entityInformationToolStripMenuItem";
            this.entityInformationToolStripMenuItem.Size = new System.Drawing.Size(418, 34);
            this.entityInformationToolStripMenuItem.Text = "Entity Information";
            // 
            // businessNamesToolStripMenuItem
            // 
            this.businessNamesToolStripMenuItem.Name = "businessNamesToolStripMenuItem";
            this.businessNamesToolStripMenuItem.Size = new System.Drawing.Size(285, 34);
            this.businessNamesToolStripMenuItem.Text = "Business Names";
            // 
            // companiesToolStripMenuItem
            // 
            this.companiesToolStripMenuItem.Name = "companiesToolStripMenuItem";
            this.companiesToolStripMenuItem.Size = new System.Drawing.Size(285, 34);
            this.companiesToolStripMenuItem.Text = "Companies";
            // 
            // incorporatedTrusteesToolStripMenuItem1
            // 
            this.incorporatedTrusteesToolStripMenuItem1.Name = "incorporatedTrusteesToolStripMenuItem1";
            this.incorporatedTrusteesToolStripMenuItem1.Size = new System.Drawing.Size(285, 34);
            this.incorporatedTrusteesToolStripMenuItem1.Text = "Incorporated Trustees";
            // 
            // manageEntitysUploadedDocumentsToolStripMenuItem
            // 
            this.manageEntitysUploadedDocumentsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.businessNamesToolStripMenuItem1,
            this.companiesToolStripMenuItem1,
            this.incorporatedTrusteesToolStripMenuItem2});
            this.manageEntitysUploadedDocumentsToolStripMenuItem.Name = "manageEntitysUploadedDocumentsToolStripMenuItem";
            this.manageEntitysUploadedDocumentsToolStripMenuItem.Size = new System.Drawing.Size(418, 34);
            this.manageEntitysUploadedDocumentsToolStripMenuItem.Text = "Manage Entity\'s Uploaded Documents";
            // 
            // businessNamesToolStripMenuItem1
            // 
            this.businessNamesToolStripMenuItem1.Name = "businessNamesToolStripMenuItem1";
            this.businessNamesToolStripMenuItem1.Size = new System.Drawing.Size(285, 34);
            this.businessNamesToolStripMenuItem1.Text = "Business Names";
            // 
            // companiesToolStripMenuItem1
            // 
            this.companiesToolStripMenuItem1.Name = "companiesToolStripMenuItem1";
            this.companiesToolStripMenuItem1.Size = new System.Drawing.Size(285, 34);
            this.companiesToolStripMenuItem1.Text = "Companies";
            // 
            // incorporatedTrusteesToolStripMenuItem2
            // 
            this.incorporatedTrusteesToolStripMenuItem2.Name = "incorporatedTrusteesToolStripMenuItem2";
            this.incorporatedTrusteesToolStripMenuItem2.Size = new System.Drawing.Size(285, 34);
            this.incorporatedTrusteesToolStripMenuItem2.Text = "Incorporated Trustees";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewUploadedDocuments});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(65, 30);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // viewUploadedDocuments
            // 
            this.viewUploadedDocuments.Name = "viewUploadedDocuments";
            this.viewUploadedDocuments.Size = new System.Drawing.Size(288, 34);
            this.viewUploadedDocuments.Text = "Uploaded Documents";
            this.viewUploadedDocuments.Click += new System.EventHandler(this.viewUploadedDocuments_Click);
            // 
            // activitiesStatisticsToolStripMenuItem
            // 
            this.activitiesStatisticsToolStripMenuItem.Name = "activitiesStatisticsToolStripMenuItem";
            this.activitiesStatisticsToolStripMenuItem.Size = new System.Drawing.Size(190, 30);
            this.activitiesStatisticsToolStripMenuItem.Text = "Activities && Statistics";
            this.activitiesStatisticsToolStripMenuItem.Click += new System.EventHandler(this.activitiesStatisticsToolStripMenuItem_Click);
            // 
            // userManagementToolStripMenuItem
            // 
            this.userManagementToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewUser,
            this.editUserToolStripMenuItem});
            this.userManagementToolStripMenuItem.Name = "userManagementToolStripMenuItem";
            this.userManagementToolStripMenuItem.Size = new System.Drawing.Size(173, 30);
            this.userManagementToolStripMenuItem.Text = "User Management";
            // 
            // addNewUser
            // 
            this.addNewUser.Name = "addNewUser";
            this.addNewUser.Size = new System.Drawing.Size(255, 34);
            this.addNewUser.Text = "Add New User";
            this.addNewUser.Click += new System.EventHandler(this.addNewUser_Click);
            // 
            // editUserToolStripMenuItem
            // 
            this.editUserToolStripMenuItem.Name = "editUserToolStripMenuItem";
            this.editUserToolStripMenuItem.Size = new System.Drawing.Size(255, 34);
            this.editUserToolStripMenuItem.Text = "Edit/Manage User";
            // 
            // settingsToolStripMenuItem1
            // 
            this.settingsToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changePasswordToolStripMenuItem});
            this.settingsToolStripMenuItem1.Name = "settingsToolStripMenuItem1";
            this.settingsToolStripMenuItem1.Size = new System.Drawing.Size(92, 30);
            this.settingsToolStripMenuItem1.Text = "Settings";
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(254, 34);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutCACEDMSToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(65, 30);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutCACEDMSToolStripMenuItem
            // 
            this.aboutCACEDMSToolStripMenuItem.Name = "aboutCACEDMSToolStripMenuItem";
            this.aboutCACEDMSToolStripMenuItem.Size = new System.Drawing.Size(256, 34);
            this.aboutCACEDMSToolStripMenuItem.Text = "About CAC EDMS";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel3});
            this.statusStrip1.Location = new System.Drawing.Point(0, 648);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 15, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1202, 46);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.toolStripStatusLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Padding = new System.Windows.Forms.Padding(5);
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(331, 39);
            this.toolStripStatusLabel1.Text = "Copyright © 2025 Logiqscope Limited";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.toolStripStatusLabel3.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken;
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Padding = new System.Windows.Forms.Padding(5);
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(14, 39);
            // 
            // tabControl
            // 
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Location = new System.Drawing.Point(0, 36);
            this.tabControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1202, 38);
            this.tabControl.TabIndex = 5;
            this.tabControl.Visible = false;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // mainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1202, 694);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.mainMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mainMenu;
            this.Name = "mainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CAC Electronic Document Management System (EDMS)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.mainForm_FormClosing);
            this.Load += new System.EventHandler(this.mainForm_Load);
            this.MdiChildActivate += new System.EventHandler(this.mainForm_MdiChildActivate);
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem necBN_;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem necLLC;
        private System.Windows.Forms.ToolStripMenuItem necIT;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem entityInformationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem businessNamesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem companiesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem incorporatedTrusteesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem manageEntitysUploadedDocumentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem businessNamesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem companiesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem incorporatedTrusteesToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem viewUploadedDocuments;
        private System.Windows.Forms.ToolStripMenuItem activitiesStatisticsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userManagementToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewUser;
        private System.Windows.Forms.ToolStripMenuItem editUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutCACEDMSToolStripMenuItem;
        private System.Windows.Forms.TabControl tabControl;
    }
}