using IronPdf;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace CAC_EDMS
{
    public partial class necLLC : Form
    {
        private string m_szPaperSource = "3";                 // 0 auto, 1 adf front, 2 adf rear, 3 adf duplex, 4 flatbed
        private string m_szShowScannerUI = "0";               // 0 off, 1 on
        private string m_szFileName = "img";
        private string m_szFileNumber = "0";                  // 0 to 999
        private string m_szFilePathName = @"C:\Twain";
        private string m_szLanguage = "0";                    // 0 English, 1 Chinese Simplified, 2 Chinese Traditional
        private string m_szScanAs = "2";                      // 0 bw, 1 gray, 2 color
        private string m_szDpiResolution = "300";             // 100, 150, 200, 240, 250, 300, 400, 500, 600, 1200
        private string m_szDocumentType = "1";                // 0 photo, 1 textwithgraphics, 2 textwithphoto, 3 text
        private string m_szFileType = "4";                    // 0 tiff, 4 jpeg
        private string m_szCompressionType = "6";             // 0 none, 5 g4, 6 jpeg
        private string m_szJpegQuality = "90";                // 40 draft, 50 good, 80 better, 90 best, 100 superior
        private string m_szSharpen = "0";                     // 0 none, 1 normal, 2 high, 3 exaggerated
        private string m_szOrthogonalRotation = "1";          // 0 none, 1 auto, 2 90, 3 180, 4 270, 5 auto 90, 6 auto 180, 7 auto 270 
        private string m_szImageRotation = "1";               // 0 0, 1 auto, 2 none, 90 90, 180 180 , 270 270, 360 360
        private string m_szBlankImageDeletion = "1";          // 1 none, 2 content
        private string m_szBlankImageDeletionPercent = "0";   // 0 to 100
        private string m_szScanner = "KODAK Scanner: i3000";
        private string m_szScannerProfile = "1";              // 1 is typically "Default" profile
        private string m_szOnePage = "0";                     // 0 scan mulitple pages, 1 scan 1 page
        private int filenumber;
        const int MAX = 100;
        private List<string> albumArray = new List<string>();
        PictureBox[] thumbNail = new PictureBox[MAX];
        Panel thumbPanel = new Panel();
        private int counter = 0;
        private int y = 13;
        private string selected_image = "";
        private int selected_image_index = 0;
        private int new_or_existing_entity = 0; //0 default, 1 New BN Entity, 2 Existing BN Entity

        private KODAKSCANSDK.Program KODAKSCANSDK = new global::KODAKSCANSDK.Program();
        IntPtr hWnd;
        public necLLC()
        {
            hWnd = this.Handle;
            InitializeComponent();
        }

        private void DisplayScanners(string strScanners)
        {
            scannerList.Items.Clear();
            foreach (var s in strScanners.Split(','))
                scannerList.Items.Add(s);
        }
        private void necLLC_Load(object sender, EventArgs e)
        {

        }

        private void PictureBox2_Click(string args)
        {
            string filename;
            if (Conversions.ToDouble(args) == 1d)
            {
                filenumber = filenumber + 1;
                if (m_szFileType == "0")
                {
                    filename = System.IO.Path.Combine(m_szFilePathName, m_szFileName + filenumber.ToString("000000") + ".tif");
                }
                else
                {
                    filename = System.IO.Path.Combine(m_szFilePathName, m_szFileName + filenumber.ToString("000000") + ".jpg");
                    albumArray.Add(filename);
                    //albumArray[counter] = filename;
                }

                System.IO.FileStream fs;
                fs = new System.IO.FileStream(filename, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                thumbNail[counter] = new PictureBox();
                thumbNail[counter].Visible = true;
                thumbNail[counter].Location = new Point(74, y);
                if (counter > 0)
                {
                    y += 220;
                    thumbNail[counter].Location = new Point(74, y);
                }
                this.Size = new Size(158, 167);
                thumbNail[counter].Size = new Size(158, 167);
                thumbNail[counter].Image = Image.FromStream(fs);
                thumbNail[counter].SizeMode = PictureBoxSizeMode.Zoom;
                thumbNail[counter].Tag = filename;
                thumbNail[counter].Name = counter.ToString(); //This servers indexing purposes
                thumbNail[counter].MouseClick += new MouseEventHandler(PictureClick);
                this.InsertThumbNail();
                pictureBox1.Image = Image.FromStream(fs);
                fs.Close();
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                counter++;
            }
        }

        public delegate void DelegateInsertThumbNail();
        private void InsertThumbNail()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new DelegateInsertThumbNail(InsertThumbNail));
                return;
            }
            try
            {
                thumbNailsPanel.Controls.Add(thumbNail[counter]);
                //this.Controls.Add(thumbNail[counter]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void PictureClick(object sender, EventArgs e)
        {
            thumbNailsPanel.Controls.Remove(thumbPanel);
            thumbPanel = null;
            thumbPanel = new Panel();
            PictureBox oPictureBox = (PictureBox)sender;
            thumbPanel.Visible = true;
            thumbPanel.Location = new Point(70, oPictureBox.Location.Y - 4);
            thumbPanel.Size = new Size(166, 175);
            thumbPanel.BackColor = Color.FromArgb(176, 196, 222);
            this.thumbNailsPanel.Controls.Add(thumbPanel);
            selected_image = oPictureBox.Tag.ToString();
            selected_image_index = Convert.ToInt32(oPictureBox.Name);
            pictureBox1.Image = oPictureBox.Image;
        }
        private void compProceed_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(compName.Text) || string.IsNullOrEmpty(rcNumber.Text)
                || privateOrPublic.SelectedItem == null || compType.SelectedItem == null || compDocType.SelectedItem == null)
            {
                MessageBox.Show("Empty fields detected. Please ensure all fields are entered.", "Missing Field(s) Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Check if Document type is miscelleaneous and if miscellaneous name is not entered, show error prompt
                if (compDocType.SelectedItem.ToString() == "Miscellaneous" && string.IsNullOrEmpty(compMisc.Text))
                {
                    MessageBox.Show("Enter a title/name for the miscellaneous document.", "Missing miscellaneous title/name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    //We can process the application further.
                    //we disbaled the fields to prevent manipulation from crooked users
                    compName.Enabled = rcNumber.Enabled = compRegDate.Enabled = compType.Enabled = privateOrPublic.Enabled = compDocType.Enabled = compMisc.Enabled = false;

                    //Prepare Scanner

                    new_or_existing_entity = 1; //To indicate the click comes from the New LLC tab
                    settingsGroupBox.Enabled = true;
                    int ExitCode;
                    string strScanners;
                    ExitCode = KODAKSCANSDK.SetLanguage(m_szLanguage);
                    if (ExitCode != 0)
                    {
                        MessageBox.Show("An error occurred: SetLanguage\n" + ExitCode.ToString("X"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    ExitCode = KODAKSCANSDK.Init(hWnd);
                    if (ExitCode != 0)
                    {
                        MessageBox.Show("An error occurred: Init\n" + ExitCode.ToString("X"));
                    }

                    strScanners = KODAKSCANSDK.SelectScanner();
                    DisplayScanners(strScanners);
                    scannerList.Enabled = openScannerBtn.Enabled = true;
                    global::KODAKSCANSDK.Program.ScanEvent += PictureBox2_Click;
                }
            }
        }

        private void compDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (compDocType.SelectedItem.ToString() == "Miscellaneous")
            {
                compMisc.Enabled = true;
            }
            else
            {
                compMisc.Text = null;
                compMisc.Enabled = false;
            }
        }

        private void resetForm1_Click(object sender, EventArgs e)
        {
            reset_form1();
        }

        private void reset_form1()
        {
            compName.Text = rcNumber.Text = compMisc.Text = null;
            compDocType.SelectedItem = privateOrPublic.SelectedItem = compType.SelectedItem = "";
            compName.Enabled = rcNumber.Enabled = compRegDate.Enabled = compDocType.Enabled = privateOrPublic.Enabled = compType.Enabled = true;
            scannerList.SelectedItem = "";
            frontRadio.Checked = rearRadio.Checked = duplexRadio.Checked = pagesCheckBox.Checked = false;
            settingsGroupBox.Enabled = false;
            editControlsGroupBox.Enabled = false;
            DeleteAll();
        }

        private void compProceed2_Click(object sender, EventArgs e)
        {
            if (compDocType2.SelectedItem == null)
            {
                MessageBox.Show("Please select a document type.", "Document Type Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Check if Document type is miscelleaneous and if miscellaneous name is not entered, show error prompt
                if (compDocType2.SelectedItem.ToString() == "Miscellaneous" && string.IsNullOrEmpty(compMisc2.Text))
                {
                    MessageBox.Show("Enter a title/name for the miscellaneous document.", "Missing miscellaneous title/name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    //We can process the application further.
                    //we disbaled the fields to prevent manipulation from crooked users
                    compDocType2.Enabled = compMisc2.Enabled = false;

                    //Prepare Scanner
                    new_or_existing_entity = 2; //Signalling it is from the existing tab that the scan section gets opened
                    settingsGroupBox.Enabled = true;
                    int ExitCode;
                    string strScanners;
                    ExitCode = KODAKSCANSDK.SetLanguage(m_szLanguage);
                    if (ExitCode != 0)
                    {
                        MessageBox.Show("An error occurred: SetLanguage\n" + ExitCode.ToString("X"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    ExitCode = KODAKSCANSDK.Init(hWnd);
                    if (ExitCode != 0)
                    {
                        MessageBox.Show("An error occurred: Init\n" + ExitCode.ToString("X"));
                    }

                    searchLLCBtn.Enabled = false;
                    strScanners = KODAKSCANSDK.SelectScanner();
                    DisplayScanners(strScanners);
                    scannerList.Enabled = openScannerBtn.Enabled = true;
                    global::KODAKSCANSDK.Program.ScanEvent += PictureBox2_Click;
                }
            }
        }

        private void resetForm2_Click(object sender, EventArgs e)
        {
            reset_form2();
        }

        private void reset_form2()
        {
            rcNumber2.Enabled = true;
            rcNumber2.Text = null;
            compName2.Text = null;
            privateOrPublic2.ResetText();
            compType2.ResetText();
            compDocType2.Enabled = false;
            compDocType2.ResetText();
            searchLLCBtn.Enabled = true;
            compMisc2.Text = null;
            compMisc2.Enabled = false;
            compProceed2.Enabled = false;
            scannerList.SelectedItem = "";
            frontRadio.Checked = rearRadio.Checked = duplexRadio.Checked = pagesCheckBox.Checked = false;
            settingsGroupBox.Enabled = false;
            editControlsGroupBox.Enabled = false;
            DeleteAll();
        }

        private void searchLLCBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rcNumber2.Text))
            {
                MessageBox.Show("Please enter a RC Number.", "RC Number Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Let's check from the Database whether this business names exist
                SqlConnection conn = new SqlConnection(Properties.Settings.Default.DB_Connection_String);
                try
                {
                    conn.Open();
                    SqlCommand comm = new SqlCommand("SELECT * FROM tbl_companies WHERE (entity_number=@EntityNumber)", conn);
                    comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = rcNumber2.Text;
                    SqlDataReader rd = comm.ExecuteReader();
                    if (!rd.HasRows)//It means this username or email exists on the database. Halt the application from progressing
                    {
                        MessageBox.Show("This Company doesn't exist, or has not been captured by this Application. Please enter a different RC Number.", "Non Existing Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        while (rd.Read())
                        {
                            compName2.Text = rd["entity_name"].ToString();
                            compClass2.Text = "Limited Liability Company";
                            privateOrPublic2.SelectedItem = rd["private_or_plc"].ToString();
                            compType2.SelectedItem = rd["company_type"].ToString();
                        }

                        //Let's remove doucment types from the dropdown that are already captured on the database.
                        rd.Close();
                        comm = new SqlCommand("SELECT document_uploaded FROM tbl_companies WHERE document_uploaded <> 'Miscellaneous'", conn);
                        rd = comm.ExecuteReader();
                        if (rd.HasRows)
                        {
                            while (rd.Read())
                            {
                                if (compDocType2.Items.Contains(rd["document_uploaded"].ToString()))
                                    compDocType2.Items.Remove(rd["document_uploaded"].ToString());
                                if (compType2.SelectedItem.ToString() == "Limited by Guarantee")
                                {
                                    if (compDocType2.Items.Contains("CAC 2 (Statement of Shares)"))
                                        compDocType2.Items.Remove("CAC 2 (Statement of Shares)");
                                    if (compDocType2.Items.Contains("CAC 2A (Return of Allotment)"))
                                        compDocType2.Items.Remove("CAC 2A (Return of Allotment)");
                                    if (compDocType2.Items.Contains("Increase Form"))
                                        compDocType2.Items.Remove("Increase Form");
                                    if (compDocType2.Items.Contains("Certificate of Increase"))
                                        compDocType2.Items.Remove("Certificate of Increase");
                                    if (compDocType2.Items.Contains("Reduction of Shares Form"))
                                        compDocType2.Items.Remove("Reduction of Shares Form");
                                    if (compDocType2.Items.Contains("Certificate of Reduction"))
                                        compDocType2.Items.Remove("Certificate of Reduction");
                                }
                            }
                        }
                        compDocType2.Enabled = true;
                        rcNumber2.Enabled = false;
                        searchLLCBtn.Enabled = false;
                        compProceed2.Enabled = true;
                        compDocType2.Refresh();
                    }
                    rd.Close();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void compDocType2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (compDocType2.SelectedItem.ToString() == "Miscellaneous")
            {
                compMisc2.Enabled = true;
            }
            else
            {
                compMisc2.Text = null;
                compMisc2.Enabled = false;
            }
        }

        private void rcNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // If you want, you can allow decimal (float) numbers
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void rcNumber2_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // If you want, you can allow decimal (float) numbers
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void openScannerBtn_Click(object sender, EventArgs e)
        {
            int ExitCode;
            scannerList.Enabled = false;
            int cnt = 0;
            ExitCode = KODAKSCANSDK.SetScanner(m_szScanner);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetScanner\n" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetFileNumber(m_szFileNumber);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetFileNumber\n" + ExitCode.ToString("X"));
                cnt++;
            }

            filenumber = Convert.ToInt32(m_szFileNumber);
            ExitCode = KODAKSCANSDK.SetFileName(m_szFileName);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetFileName\n" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetFilePathName(m_szFilePathName);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetFilePathName\n" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.OpenScanner(hWnd);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: OpenScanner\n" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetScannerProfile(m_szScannerProfile);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetScannerProfile\n" + ExitCode.ToString("X"));
                cnt++;
            }

            if (cnt == 0)//There is no error so, enable the parameters settings
            {
                paramtersGroupBox.Enabled = true;
                openScannerBtn.Enabled = false;
            }
        }

        private void scanBtn_Click(object sender, EventArgs e)
        {
            int ExitCode;
            //Beginning of Settings application on scanner
            int cnt = 0;

            ExitCode = KODAKSCANSDK.SetPaperSource(m_szPaperSource);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetPaperSource" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetScanAs(m_szScanAs);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetScanAs" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetDocumentType(m_szDocumentType);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetDocumentType" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetDPIResolution(m_szDpiResolution);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetDPIResolution" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetFileType(m_szFileType);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetFileType" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetCompressionType(m_szCompressionType);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetCompressionType" + ExitCode.ToString("X"));
                cnt++;
            }

            if (m_szCompressionType == "6")
            {
                ExitCode = KODAKSCANSDK.SetJPEGQuality(m_szJpegQuality);
                if (ExitCode != 0)
                {
                    MessageBox.Show("An error occurred: SetJPEGQuality" + ExitCode.ToString("X"));
                    cnt++;
                }
            }

            if (m_szScanAs != "0")
            {
                ExitCode = KODAKSCANSDK.SetSharpen(m_szSharpen);
                if (ExitCode != 0)
                {
                    MessageBox.Show("An error occurred: SetSharpen" + ExitCode.ToString("X"));
                    cnt++;
                }
            }

            ExitCode = KODAKSCANSDK.SetImageRotation(m_szImageRotation);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetImageRotation" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetOrthogonalRotation(m_szOrthogonalRotation);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetOrthogonalRotation" + ExitCode.ToString("X"));
                cnt++;
            }

            ExitCode = KODAKSCANSDK.SetBlankImageDeletion(m_szBlankImageDeletion);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: SetBlankImageDeletion" + ExitCode.ToString("X"));
                cnt++;
            }

            if (m_szBlankImageDeletion == "2")
            {
                ExitCode = KODAKSCANSDK.SetBlankImageDeletionPercent(m_szBlankImageDeletionPercent);
                if (ExitCode != 0)
                {
                    MessageBox.Show("An error occurred: SetBlankImageDeletionPercent" + ExitCode.ToString("X"));
                    cnt++;
                }
            }

            ExitCode = KODAKSCANSDK.ShowScannerUI(m_szShowScannerUI);
            if (ExitCode != 0)
            {
                MessageBox.Show("An error occurred: ShowScannerUI" + ExitCode.ToString("X"));
                cnt++;
            }
            //End of Settings application on scanner

            if (cnt == 0) //Then we're good to start scanning
            {
                ExitCode = KODAKSCANSDK.StartScan(m_szOnePage, hWnd);
                if (ExitCode != 0)
                {
                    MessageBox.Show("An error occurred: StartScan" + ExitCode.ToString("X"));
                }
                editControlsGroupBox.Enabled = true;
            }
        }

        private void saveAndDocumentBtn_Click(object sender, EventArgs e)
        {
            //We close the scanner
            int ExitCode;
            ExitCode = KODAKSCANSDK.CloseScanner();
            if (ExitCode != 0)
            {
                Interaction.MsgBox("An error occurred: CloseScanner" + Constants.vbCrLf + ExitCode.ToString("X"));
            }

            if (new_or_existing_entity == 1) //Meaning we're dealing with the new entry form
            {
                //Now open connection and proceed
                SqlConnection conn = new SqlConnection(Properties.Settings.Default.DB_Connection_String);
                try
                {
                    conn.Open();
                    /*
                     First of all, we need to check if this record exists on the Database. We use the RC and classification
                     */
                    SqlCommand comm = new SqlCommand("SELECT * FROM tbl_entities WHERE (entity_number=@EntityNumber AND  entity_type=@EntityType)", conn);
                    comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = rcNumber.Text;
                    comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = compClass.Text;
                    SqlDataReader rd = comm.ExecuteReader();
                    if (rd.HasRows)//It means this username or email exists on the database. Halt the application from progressing
                    {
                        MessageBox.Show("Records with the same Entity Number already Exists.", "Existing Company", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        rd.Close();
                    }
                    else//It means this entry hasnt been captured before. Proceed to capture data
                    {
                        rd.Close();
                        //First, Insert into Entity Table
                        comm = new SqlCommand("INSERT INTO tbl_entities VALUES (@EntityName, @EntityNumber, @EntityType, @EntityDateRegistered, @EntryDatetime, @Username)", conn);
                        comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = compName.Text;
                        comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = rcNumber.Text;
                        comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = "Limited Liability Company";
                        comm.Parameters.Add("@EntityDateRegistered", SqlDbType.DateTime).Value = compRegDate.Value;
                        comm.Parameters.Add("@EntryDatetime", SqlDbType.DateTime).Value = DateTime.Now;
                        comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                        // Let's ask the db to execute the query
                        int rowsAdded = comm.ExecuteNonQuery();
                        if (rowsAdded > 0) //We can be sure the entity details have been captured successfully on the DB
                        {
                            //Now we populate the activity table
                            string ActivityCode = "SC-" + DateTime.Now.ToString("yyyyMMddHHmmssffff");
                            comm = new SqlCommand("INSERT INTO tbl_activities (activity_code,  activity_details, datetime_of_activity, browser, ip_address, operating_system, username) VALUES (@ActivityCode, @Activity, @ActivityDate, '-', '-', 'Windows', @Username)", conn);
                            comm.Parameters.Add("@ActivityCode", SqlDbType.NVarChar).Value = ActivityCode;
                            comm.Parameters.Add("@Activity", SqlDbType.NVarChar).Value = "Archiving " + compDocType.Text + " for " + compName.Text + " (" + rcNumber.Text + ")";
                            comm.Parameters.Add("@ActivityDate", SqlDbType.DateTime).Value = DateTime.Now;
                            comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                            rowsAdded = comm.ExecuteNonQuery();
                            if (rowsAdded > 0) //We can be sure the activity details have been captured successfully on the DB
                            {
                                comm = new SqlCommand("INSERT INTO tbl_companies (private_or_plc, company_type, entity_name, entity_number, username, activity_code, document_uploaded, doc_scan_date) " +
                                "VALUES(@PrivateOrPlc, @CompType, @EntityName, @EntityNumber, @Username, @ActivityCode, @DocUploaded, @ScanDate)", conn);
                                comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = compName.Text;
                                comm.Parameters.Add("@PrivateOrPlc", SqlDbType.NVarChar).Value = privateOrPublic.Text;
                                comm.Parameters.Add("@CompType", SqlDbType.NVarChar).Value = compType.Text;
                                comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = rcNumber.Text;
                                comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                                comm.Parameters.Add("@ActivityCode", SqlDbType.NVarChar).Value = ActivityCode;
                                comm.Parameters.Add("@DocUploaded", SqlDbType.NVarChar).Value = compDocType.Text;
                                comm.Parameters.Add("@ScanDate", SqlDbType.DateTime).Value = DateTime.Now;
                                rowsAdded = comm.ExecuteNonQuery();
                                if (rowsAdded > 0)
                                {
                                    //Here, we check whether the user is capturing a miscellaneous document or the main documents
                                    if (compDocType.SelectedItem.ToString() == "Miscellaneous")
                                    {
                                        //Proceed to add entry to miscellaneous table
                                        comm = new SqlCommand("INSERT INTO tbl_miscellaneous (entity_name, entity_number, entity_type, title, scan_date, scanned_by) VALUES(@EntityName, @EntityNumber, @EntityType, @Title, @ScanDate, @ScannedBy)", conn);
                                        comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = compName.Text;
                                        comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = rcNumber.Text;
                                        comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = compClass.Text;
                                        comm.Parameters.Add("@Title", SqlDbType.NVarChar).Value = compMisc.Text;
                                        comm.Parameters.Add("@ScanDate", SqlDbType.DateTime).Value = DateTime.Now;
                                        comm.Parameters.Add("@ScannedBy", SqlDbType.NVarChar).Value = Program.user_name;
                                        rowsAdded = comm.ExecuteNonQuery();
                                        if (rowsAdded <= 0) //We can be sure the miscellaneous details have not been successfully captured on the DB
                                        {
                                            MessageBox.Show("Error in saving Miscellaneous data.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Error in saving Company data.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                //Here you can proceed with uploading documents
                                MessageBox.Show("Data Successfully Saved. Now Uploading the " + compDocType.Text + " document to the server...", "Data Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                if (Directory.Exists(@"C:\Twain"))
                                {
                                    var ImageFiles = System.IO.Directory.EnumerateFiles(@"C:\Twain").Where(f => f.EndsWith(".jpg") || f.EndsWith(".jpeg"));

                                    string folder = compDocType.SelectedItem.ToString();
                                    string entity = rcNumber.Text;
                                    string miscFile = compMisc.Text;
                                    string subdir = @"\\10.0.8.225\Archives\LLC\" + entity + "\\" + folder;
                                    NetworkCredential theNetworkCredential = new NetworkCredential("yyahaya@cac.gov.ng", "@87.Com#", "cac.gov.ng");
                                    CredentialCache theNetcache = new CredentialCache();
                                    theNetcache.Add(new Uri(@"\\10.0.8.225"), "Digest", theNetworkCredential);

                                    if (!Directory.Exists(subdir))
                                    {
                                        try
                                        {
                                            Directory.CreateDirectory(subdir);
                                        }
                                        catch (Exception ex)
                                        {
                                            MessageBox.Show(ex.Message);
                                            return;
                                        }
                                    }

                                    // Converts the images to a PDF and save it.
                                    if (compDocType.SelectedItem.ToString() == "Miscellaneous")
                                    {
                                        ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + "\\" + miscFile + ".pdf");
                                    }
                                    else
                                        ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + "\\" + folder + ".pdf");

                                    //Now save data, archive document, and Reset Forms
                                    MessageBox.Show(compDocType.SelectedItem.ToString() + " for " + compName.Text + " has been successfully archived", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    reset_form1();

                                    //Now delete the scanned images after archiving has been successfully done
                                    System.IO.DirectoryInfo di = new DirectoryInfo(@"C:\Twain");
                                    foreach (FileInfo file in di.GetFiles())
                                    {
                                        file.Delete();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("The Twain directory is missing. Contact Administrator", "Scanned Documents Directory Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Activity data not saved. Contact Administrator.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Entity data not saved. Contact Administrator.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            //We are dealing with form for exisitng entity
            //Here, Only activities, business names, or miscellaneous tables get affected. Entity table is excluded here.
            {
                SqlConnection conn = new SqlConnection(Properties.Settings.Default.DB_Connection_String);
                try
                {
                    conn.Open();
                    //Now we populate the activity table
                    string ActivityCode = "SC-" + DateTime.Now.ToString("yyyyMMddHHmmssffff");
                    SqlCommand comm = new SqlCommand("INSERT INTO tbl_activities (activity_code,  activity_details, datetime_of_activity, browser, ip_address, operating_system, username) VALUES (@ActivityCode, @Activity, @ActivityDate, '-', '-', 'Windows', @Username)", conn);
                    comm.Parameters.Add("@ActivityCode", SqlDbType.NVarChar).Value = ActivityCode;
                    comm.Parameters.Add("@Activity", SqlDbType.NVarChar).Value = "Archiving " + compDocType2.Text + " for " + compName2.Text + " (" + rcNumber2.Text + ")";
                    comm.Parameters.Add("@ActivityDate", SqlDbType.DateTime).Value = DateTime.Now;
                    comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                    int rowsAdded = comm.ExecuteNonQuery();
                    if (rowsAdded > 0) //We can be sure the activity details have been captured successfully on the DB
                    {
                        comm = new SqlCommand("INSERT INTO tbl_companies (private_or_plc, company_type, entity_name, entity_number, username, activity_code, document_uploaded, doc_scan_date) " +
                                "VALUES(@PrivateOrPlc, @CompType, @EntityName, @EntityNumber, @Username, @ActivityCode, @DocUploaded, @ScanDate)", conn);
                        comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = compName2.Text;
                        comm.Parameters.Add("@PrivateOrPlc", SqlDbType.NVarChar).Value = privateOrPublic2.Text;
                        comm.Parameters.Add("@CompType", SqlDbType.NVarChar).Value = compType2.Text;
                        comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = rcNumber2.Text;
                        comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                        comm.Parameters.Add("@ActivityCode", SqlDbType.NVarChar).Value = ActivityCode;
                        comm.Parameters.Add("@DocUploaded", SqlDbType.NVarChar).Value = compDocType2.Text;
                        comm.Parameters.Add("@ScanDate", SqlDbType.DateTime).Value = DateTime.Now;
                        rowsAdded = comm.ExecuteNonQuery();
                        if (rowsAdded > 0)
                        {
                            //Here, we check whether the user is capturing a miscellaneous document or the main documents
                            if (compDocType2.SelectedItem.ToString() == "Miscellaneous")
                            {
                                //Proceed to add entry to miscellaneous table
                                comm = new SqlCommand("INSERT INTO tbl_miscellaneous (entity_name, entity_number, entity_type, title, scan_date, scanned_by) VALUES(@EntityName, @EntityNumber, @EntityType, @Title, @ScanDate, @ScannedBy)", conn);
                                comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = compName2.Text;
                                comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = rcNumber2.Text;
                                comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = compClass2.Text;
                                comm.Parameters.Add("@Title", SqlDbType.NVarChar).Value = compMisc2.Text;
                                comm.Parameters.Add("@ScanDate", SqlDbType.DateTime).Value = DateTime.Now;
                                comm.Parameters.Add("@ScannedBy", SqlDbType.NVarChar).Value = Program.user_name;
                                rowsAdded = comm.ExecuteNonQuery();
                                if (rowsAdded <= 0) //We can be sure the miscellaneous details have not been successfully captured on the DB
                                {
                                    MessageBox.Show("Error in saving Miscellaneous data.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Error in saving Company data.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        //Here you can proceed with uploading documents
                        MessageBox.Show("Data Successfully Saved. Now Uploading the " + compDocType2.Text + " document to the server...", "Data Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (Directory.Exists(@"C:\Twain"))
                        {
                            var ImageFiles = System.IO.Directory.EnumerateFiles(@"C:\Twain").Where(f => f.EndsWith(".jpg") || f.EndsWith(".jpeg"));

                            string folder = compDocType2.SelectedItem.ToString();
                            string entity = rcNumber2.Text;
                            string miscFile = compMisc2.Text;
                            string subdir = @"\\10.0.8.225\Archives\LLC\" + entity + "\\" + folder;
                            NetworkCredential theNetworkCredential = new NetworkCredential("yyahaya@cac.gov.ng", "@87.Com#", "cac.gov.ng");
                            CredentialCache theNetcache = new CredentialCache();
                            theNetcache.Add(new Uri(@"\\10.0.8.225"), "Digest", theNetworkCredential);
                            if (!Directory.Exists(subdir))
                            {
                                try
                                {
                                    Directory.CreateDirectory(subdir);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                    return;
                                }
                            }
                            // Converts the images to a PDF and save it.
                            if (compDocType2.SelectedItem.ToString() == "Miscellaneous")
                            {
                                ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + "\\" + miscFile + ".pdf");
                            }
                            else
                                ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + "\\" + folder + ".pdf");

                            //Now save data, archive document, and Reset Forms
                            MessageBox.Show(compDocType2.SelectedItem.ToString() + " for " + compName2.Text + " has been successfully archived", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            reset_form2();

                            //Now delete the scanned images after archiving has been successfully done
                            System.IO.DirectoryInfo di = new DirectoryInfo(@"C:\Twain");
                            foreach (FileInfo file in di.GetFiles())
                            {
                                file.Delete();
                            }
                        }
                        else
                        {
                            MessageBox.Show("The Twain directory is missing. Contact Administrator", "Scanned Documents Directory Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            global::KODAKSCANSDK.Program.ScanEvent -= PictureBox2_Click;
        }

        private void DeleteAll()
        {
            foreach (string item in albumArray)
            {
                this.thumbNailsPanel.Controls.Remove(thumbNail[albumArray.IndexOf(item)]);
                File.Delete(item);
            }
            albumArray.Clear();

            counter = 0;

            //Now, erase array
            for (int i = 0; i < MAX; i++)
            {
                thumbNail[i] = null;
            }

            //Now Remove the last thumbnail
            y = 13;
            this.thumbNailsPanel.Controls.Remove(thumbPanel);
            pictureBox1.Image = null;
            selected_image = null;
            pictureBox1.Refresh();
        }

        private void compType_SelectedIndexChanged(object sender, EventArgs e)
        {
            compDocType.ResetText();
            if (compType.SelectedItem.ToString() == "Limited by Guarantee")
            {
                if (compDocType.Items.Contains("CAC 2 (Statement of Shares)"))
                    compDocType.Items.Remove("CAC 2 (Statement of Shares)");
                if (compDocType.Items.Contains("CAC 2A (Return of Allotment)"))
                    compDocType.Items.Remove("CAC 2A (Return of Allotment)");
                if (compDocType.Items.Contains("Increase Form"))
                    compDocType.Items.Remove("Increase Form");
                if (compDocType.Items.Contains("Certificate of Increase"))
                    compDocType.Items.Remove("Certificate of Increase");
                if (compDocType.Items.Contains("Reduction of Shares Form"))
                    compDocType.Items.Remove("Reduction of Shares Form");
                if (compDocType.Items.Contains("Certificate of Reduction"))
                    compDocType.Items.Remove("Certificate of Reduction");
            }
            else
            {
                if (!compDocType.Items.Contains("CAC 2 (Statement of Shares)"))
                    compDocType.Items.Insert(3, "CAC 2 (Statement of Shares)");
                if (!compDocType.Items.Contains("CAC 2A (Return of Allotment)"))
                    compDocType.Items.Insert(4, "CAC 2A (Return of Allotment)");
                if (!compDocType.Items.Contains("Increase Form"))
                    compDocType.Items.Insert(14, "Increase Form");
                if (!compDocType.Items.Contains("Certificate of Increase"))
                    compDocType.Items.Insert(15, "Certificate of Increase");
                if (!compDocType.Items.Contains("Reduction of Shares Form"))
                    compDocType.Items.Insert(16, "Reduction of Shares Form");
                if (!compDocType.Items.Contains("Certificate of Reduction"))
                    compDocType.Items.Insert(17, "Certificate of Reduction");
            }
            compDocType.Refresh();
        }

        private void antiClockwiseBtn_Click(object sender, EventArgs e)
        {
            Bitmap bitmap1 = (Bitmap)Bitmap.FromFile(@"" + selected_image);
            bitmap1.RotateFlip(RotateFlipType.Rotate270FlipNone);
            EncoderParameter parameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Compression, 4);
            ImageCodecInfo encoder = getEncoder(ImageFormat.Jpeg);
            EncoderParameters encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = parameter;
            bitmap1.Save(@"" + selected_image, encoder, encoderParams);
            thumbNail[selected_image_index].Image = bitmap1;
            pictureBox1.Image = bitmap1;
        }

        private void clockwiseBtn_Click(object sender, EventArgs e)
        {
            Bitmap bitmap1 = (Bitmap)Bitmap.FromFile(@"" + selected_image);
            bitmap1.RotateFlip(RotateFlipType.Rotate90FlipNone);
            EncoderParameter parameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Compression, 4);
            ImageCodecInfo encoder = getEncoder(ImageFormat.Jpeg);
            EncoderParameters encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = parameter;
            bitmap1.Save(@"" + selected_image, encoder, encoderParams);
            thumbNail[selected_image_index].Image = bitmap1;
            pictureBox1.Image = bitmap1;
        }
        private ImageCodecInfo getEncoder(ImageFormat format)
        {

            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            foreach (ImageCodecInfo codec in codecs)
                if (codec.FormatID == format.Guid)
                    return codec;

            return null;
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selected_image))
            {
                MessageBox.Show("Select a document thumb nail to delete", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this document\n(" + selected_image + ")?", "Deletion Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    albumArray.Remove(selected_image);
                    File.Delete(selected_image);
                    counter--;

                    //Now, adjust the thumb nails
                    for (int i = selected_image_index; i < albumArray.Count; i++)
                    {
                        thumbNail[i].Image = thumbNail[i + 1].Image;
                        thumbNail[i].Tag = thumbNail[i + 1].Tag;
                        thumbNail[i].Name = thumbNail[i + 1].Name;
                        thumbNail[i].Refresh();
                    }

                    //Now Remove the last thumbnail
                    y = 13;
                    if (albumArray.Count > 0)
                        y = thumbNail[albumArray.Count - 1].Location.Y; //This is useful should a user scans additional documents for displaying thumbnails in the right offset
                    thumbNailsPanel.Controls.Remove(thumbNail[albumArray.Count]);
                    this.thumbNailsPanel.Controls.Remove(thumbPanel);
                    pictureBox1.Image = null;
                    selected_image = null;
                    pictureBox1.Refresh();
                }
                else
                {
                    ;
                }
            }
        }

        private void deleteAllBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete every document scanned (now)?", "Deletion Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                foreach (string item in albumArray)
                {
                    this.thumbNailsPanel.Controls.Remove(thumbNail[albumArray.IndexOf(item)]);
                    File.Delete(item);
                }
                albumArray.Clear();

                counter = 0;

                //Now, erase array
                for (int i = 0; i < MAX; i++)
                {
                    thumbNail[i] = null;
                }

                //Now Remove the last thumbnail
                y = 13;
                this.thumbNailsPanel.Controls.Remove(thumbPanel);
                pictureBox1.Image = null;
                selected_image = null;
                pictureBox1.Refresh();
            }
        }

        private void frontRadio_CheckedChanged(object sender, EventArgs e)
        {
            m_szPaperSource = "1";
        }

        private void rearRadio_CheckedChanged(object sender, EventArgs e)
        {
            m_szPaperSource = "2";
        }

        private void duplexRadio_CheckedChanged(object sender, EventArgs e)
        {
            m_szPaperSource = "3";
        }
    }
}
