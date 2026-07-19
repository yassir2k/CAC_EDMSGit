using IronBarCode;
using IronPdf;
using IronPdf.Editing;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Windows.Forms;
using MessageBox = System.Windows.Forms.MessageBox;

namespace CAC_EDMS
{
    public partial class necBN : Form
    {
        //private string [] str = new string [2];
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
        private int submission_flag = 0; //This helps to check whether continuos scanning for the same enitity is enabled. You do not have to enter the BN details again, just the doctype and proceed.

        private KODAKSCANSDK.Program KODAKSCANSDK = new global::KODAKSCANSDK.Program();
        IntPtr hWnd;

        public necBN()
        {
            hWnd = this.Handle;
            InitializeComponent();
        }

        private void necBN_Load(object sender, EventArgs e)
        {


        }

        private void bnProceed_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(bnName.Text) || string.IsNullOrEmpty(bnNumber.Text) || bnDocType.SelectedItem == null)
            {
                MessageBox.Show("Empty fields detected. Please ensure all fields are entered.", "Missing Field(s) Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Check if Document type is miscelleaneous and if miscellaneous name is not entered, show error prompt
                if (bnDocType.SelectedItem.ToString() == "Miscellaneous" && string.IsNullOrEmpty(bnMisc.Text))
                {
                    MessageBox.Show("Enter a title/name for the miscellaneous document.", "Missing miscellaneous title/name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    //We process the application further.
                    //Let's check from the Database whether this business names exist
                    SqlConnection conn = new SqlConnection(Properties.Settings.Default.DB_Connection_String);
                    try
                    {
                        conn.Open();
                        SqlCommand comm = new SqlCommand("SELECT * FROM tbl_business_names WHERE (entity_number=@EntityNumber)", conn);
                        comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber.Text;
                        SqlDataReader rd = comm.ExecuteReader();
                        if (rd.HasRows)//It means this Business Names exists on the DB. Halt the application from progressing
                        {
                            MessageBox.Show("This Business Names has been captured before. Use the 'Existing Business Names' tab to add addtional documents to this Business Names.", "Non Existing Business Names", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            rd.Close();
                            conn.Close();
                            //we disbaled the fields to prevent manipulation from crooked users
                            bnName.Enabled = bnNumber.Enabled = bnRegDate.Enabled = bnDocType.Enabled = bnMisc.Enabled = false;

                            //Prepare Scanner
                            new_or_existing_entity = 1;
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
                            global::KODAKSCANSDK.Program.ScanEvent += PictureBox1_Click;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }

        private void DisplayScanners(string strScanners)
        {
            scannerList.Items.Clear();
            foreach (var s in strScanners.Split(','))
                scannerList.Items.Add(s);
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

        private void documentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bnDocType.SelectedItem.ToString() == "Miscellaneous")
            {
                bnMisc.Enabled = true;
            }
            else
            {
                bnMisc.Text = null;
                bnMisc.Enabled = false;
            }
        }

        private void applySettingsBtn_Click(object sender, EventArgs e)
        {

        }

        private void pagesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (pagesCheckBox.Checked)
            {
                m_szOnePage = "1";
            }
            else
            {
                m_szOnePage = "0";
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
                try
                {
                    ExitCode = KODAKSCANSDK.StartScan(m_szOnePage, hWnd);
                    if (ExitCode != 0)
                    {
                        MessageBox.Show("An error occurred: StartScan" + ExitCode.ToString("X"));
                    }
                    editControlsGroupBox.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void necBN_FormClosing(object sender, FormClosingEventArgs e)
        {
            KODAKSCANSDK = null;
        }
        private void PictureBox1_Click(string args)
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

        private void closeScannerBtn_Click(object sender, EventArgs e)
        {
            int ExitCode;
            ExitCode = KODAKSCANSDK.CloseScanner();
            if (ExitCode != 0)
            {
                Interaction.MsgBox("An error occurred: CloseScanner" + Constants.vbCrLf + ExitCode.ToString("X"));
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
        private ImageCodecInfo getEncoder(ImageFormat format)
        {

            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            foreach (ImageCodecInfo codec in codecs)
                if (codec.FormatID == format.Guid)
                    return codec;

            return null;
        }

        private void searchBNBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(bnNumber2.Text))
            {
                MessageBox.Show("Please enter a Business Names reigstration number.", "BN Number Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Let's check from the Database whether this business names exist
                SqlConnection conn = new SqlConnection(Properties.Settings.Default.DB_Connection_String);
                try
                {
                    conn.Open();
                    SqlCommand comm = new SqlCommand("SELECT * FROM tbl_entities WHERE (entity_number=@EntityNumber AND  entity_type=@EntityType)", conn);
                    comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber2.Text;
                    comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = bnClass2.Text;
                    SqlDataReader rd = comm.ExecuteReader();
                    if (!rd.HasRows)//It means this username or email exists on the database. Halt the application from progressing
                    {
                        MessageBox.Show("This Business Names doesn't exist, or has not been captured by this Application. Please enter a different BN Number.", "Non Existing Business Names", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        while (rd.Read())
                        {
                            bnName2.Text = rd["entity_name"].ToString();
                            bnClass2.Text = rd["entity_type"].ToString();
                        }

                        //Let's remove doucment types from the dropdown that are already captured on the database.
                        rd.Close();
                        comm = new SqlCommand("SELECT document_uploaded FROM tbl_business_names WHERE document_uploaded <> 'Miscellaneous'", conn);
                        rd = comm.ExecuteReader();
                        if (rd.HasRows)
                        {
                            while (rd.Read())
                            {
                                if (docType2.Items.Contains(rd["document_uploaded"].ToString()))
                                    docType2.Items.Remove(rd["document_uploaded"].ToString());
                            }
                        }
                        docType2.Enabled = true;
                        bnNumber2.Enabled = false;
                        searchBNBtn.Enabled = false;
                        proceedBtn2.Enabled = true;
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

        private void docType2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (docType2.SelectedItem.ToString() == "Miscellaneous")
            {
                bnMisc2.Enabled = true;
            }
            else
            {
                bnMisc2.Text = null;
                bnMisc2.Enabled = false;
            }
        }

        private void resetForm2_Click(object sender, EventArgs e)
        {
            reset_form2();
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            settingsGroupBox.Enabled = false;
        }

        private void proceedBtn2_Click(object sender, EventArgs e)
        {
            if (docType2.SelectedItem == null)
            {
                MessageBox.Show("Please select a document type.", "Document Type Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Check if Document type is miscelleaneous and if miscellaneous name is not entered, show error prompt
                if (docType2.SelectedItem.ToString() == "Miscellaneous" && string.IsNullOrEmpty(bnMisc2.Text))
                {
                    MessageBox.Show("Enter a title/name for the miscellaneous document.", "Missing miscellaneous title/name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    //We can process the application further.
                    //we disbaled the fields to prevent manipulation from crooked users
                    docType2.Enabled = bnMisc2.Enabled = false;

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
                    searchBNBtn.Enabled = false;
                    strScanners = KODAKSCANSDK.SelectScanner();
                    DisplayScanners(strScanners);
                    scannerList.Enabled = openScannerBtn.Enabled = true;
                    global::KODAKSCANSDK.Program.ScanEvent += PictureBox1_Click;
                }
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
                    comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber.Text;
                    comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = bnClass.Text;
                    SqlDataReader rd = comm.ExecuteReader();
                    if (rd.HasRows)//It means this username or email exists on the database. Halt the application from progressing
                    {
                        MessageBox.Show("Records with the same Entity Number already Exists.", "Existing Business Names", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        rd.Close();
                    }
                    else//It means this entry hasnt been captured before. Proceed to capture data
                    {
                        rd.Close();
                        //First, Insert into Entity Table
                        comm = new SqlCommand("INSERT INTO tbl_entities VALUES (@EntityName, @EntityNumber, @EntityType, @EntityDateRegistered, @EntryDatetime, @Username)", conn);
                        comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = bnName.Text;
                        comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber.Text;
                        comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = "Business Names";
                        comm.Parameters.Add("@EntityDateRegistered", SqlDbType.DateTime).Value = bnRegDate.Value;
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
                            comm.Parameters.Add("@Activity", SqlDbType.NVarChar).Value = "Archiving " + bnDocType.Text + " for " + bnName.Text + " (" + bnNumber.Text + ")";
                            comm.Parameters.Add("@ActivityDate", SqlDbType.DateTime).Value = DateTime.Now;
                            comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                            rowsAdded = comm.ExecuteNonQuery();
                            if (rowsAdded > 0) //We can be sure the activity details have been captured successfully on the DB
                            {
                                comm = new SqlCommand("INSERT INTO tbl_business_names (entity_name, entity_number, username, activity_code,  document_uploaded, doc_scan_date) VALUES(@EntityName, @EntityNumber, @Username, @ActivityCode, @DocUploaded, @ScanDate)", conn);
                                comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = bnName.Text;
                                comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber.Text;
                                comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                                comm.Parameters.Add("@ActivityCode", SqlDbType.NVarChar).Value = ActivityCode;
                                comm.Parameters.Add("@DocUploaded", SqlDbType.NVarChar).Value = bnDocType.Text;
                                comm.Parameters.Add("@ScanDate", SqlDbType.DateTime).Value = DateTime.Now;
                                rowsAdded = comm.ExecuteNonQuery();
                                if (rowsAdded > 0)
                                {
                                    //Here, we check whether the user is capturing a miscellaneous document or the main documents
                                    if (bnDocType.SelectedItem.ToString() == "Miscellaneous")
                                    {
                                        //Proceed to add entry to miscellaneous table
                                        comm = new SqlCommand("INSERT INTO tbl_miscellaneous (entity_name, entity_number, entity_type, title, scan_date, scanned_by) VALUES(@EntityName, @EntityNumber, @EntityType, @Title, @ScanDate, @ScannedBy)", conn);
                                        comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = bnName.Text;
                                        comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber.Text;
                                        comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = bnClass.Text;
                                        comm.Parameters.Add("@Title", SqlDbType.NVarChar).Value = bnMisc.Text;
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
                                    MessageBox.Show("Error in saving Business Names data.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                //Here you can proceed with uploading documents
                                MessageBox.Show("Data Successfully Saved. Now Uploading the " + bnDocType.Text + " document to the server...", "Data Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                if (Directory.Exists(@"C:\Twain"))
                                {
                                    var ImageFiles = System.IO.Directory.EnumerateFiles(@"C:\\Twain").Where(f => f.EndsWith(".jpg") || f.EndsWith(".jpeg"));

                                    string folder = bnDocType.SelectedItem.ToString();
                                    string entity = bnNumber.Text;
                                    string miscFile = bnMisc.Text;
                                    var s = new SecureString();
                                    //s = ConvertToSecureString(@"@87.Com#");
                                    NetworkCredential theNetworkCredential = new NetworkCredential();
                                    //theNetworkCredential.Domain = "cac.gov.ng";
                                    theNetworkCredential.UserName = "yyahaya";
                                    theNetworkCredential.Password = "@87.Com#";
                                    CredentialCache theNetcache = new CredentialCache();
                                    theNetcache.Add(new Uri(@"\\10.0.8.225\Archives"), "Basic", theNetworkCredential);
                                    string subdir = @"\\10.0.8.225\Archives\BN\" + entity + "\\" + folder;
                                    using (new NetworkConnection(@"\\10.0.8.225\Archives", theNetworkCredential))
                                    {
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
                                        if (bnDocType.SelectedItem.ToString() == "Miscellaneous")
                                        {
                                            IronPdf.ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + @"\" + miscFile + ".pdf");
                                        }
                                        else
                                            IronPdf.ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + @"\" + folder + ".pdf");

                                        //Now save data, archive document, and Reset Forms
                                        MessageBox.Show(bnDocType.SelectedItem.ToString() + " for " + bnName.Text + " has been successfully archived", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        reset_form1();

                                        //Now delete the scanned images after archiving has been successfully done
                                        System.IO.DirectoryInfo di = new DirectoryInfo(@"C:\Twain");
                                        foreach (FileInfo file in di.GetFiles())
                                        {
                                            file.Delete();
                                        }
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
                    comm.Parameters.Add("@Activity", SqlDbType.NVarChar).Value = "Archiving " + docType2.Text + " for " + bnName2.Text + " (" + bnNumber2.Text + ")";
                    comm.Parameters.Add("@ActivityDate", SqlDbType.DateTime).Value = DateTime.Now;
                    comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                    int rowsAdded = comm.ExecuteNonQuery();
                    if (rowsAdded > 0) //We can be sure the activity details have been captured successfully on the DB
                    {
                        comm = new SqlCommand("INSERT INTO tbl_business_names (entity_name, entity_number, username, activity_code,  document_uploaded, doc_scan_date) VALUES(@EntityName, @EntityNumber, @Username, @ActivityCode, @DocUploaded, @ScanDate)", conn);
                        comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = bnName2.Text;
                        comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber2.Text;
                        comm.Parameters.Add("@Username", SqlDbType.NVarChar).Value = Program.user_name;
                        comm.Parameters.Add("@ActivityCode", SqlDbType.NVarChar).Value = ActivityCode;
                        comm.Parameters.Add("@DocUploaded", SqlDbType.NVarChar).Value = docType2.Text;
                        comm.Parameters.Add("@ScanDate", SqlDbType.DateTime).Value = DateTime.Now;
                        rowsAdded = comm.ExecuteNonQuery();

                        if (rowsAdded > 0)
                        {
                            //Here, we check whether the user is capturing a miscellaneous document or the main documents
                            if (docType2.SelectedItem.ToString() == "Miscellaneous")
                            {

                                if (rowsAdded > 0) //We can be sure the activity details have been captured successfully on the DB
                                {
                                    //Proceed to add entry to miscellaneous table
                                    comm = new SqlCommand("INSERT INTO tbl_miscellaneous (entity_name, entity_number, entity_type, title, scan_date, scanned_by) VALUES(@EntityName, @EntityNumber, @EntityType, @Title, @ScanDate, @ScannedBy)", conn);
                                    comm.Parameters.Add("@EntityName", SqlDbType.NVarChar).Value = bnName2.Text;
                                    comm.Parameters.Add("@EntityNumber", SqlDbType.NVarChar).Value = bnNumber2.Text;
                                    comm.Parameters.Add("@EntityType", SqlDbType.NVarChar).Value = bnClass2.Text;
                                    comm.Parameters.Add("@Title", SqlDbType.NVarChar).Value = bnMisc2.Text;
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
                        }
                        else
                        {
                            MessageBox.Show("Error in saving Business Names (non-miscellaenous) data.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        //Here you can proceed with uploading documents
                        MessageBox.Show("Data Successfully Saved. Now Uploading the " + docType2.Text + " document to the server...", "Data Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (Directory.Exists(@"C:\Twain"))
                        {
                            var ImageFiles = System.IO.Directory.EnumerateFiles(@"C:\Twain").Where(f => f.EndsWith(".jpg") || f.EndsWith(".jpeg"));

                            string folder = docType2.SelectedItem.ToString();
                            string entity = bnNumber2.Text;
                            string miscFile = bnMisc2.Text;
                            string subdir = @"\\10.0.8.225\Archives\BN\" + entity + "\\" + folder;
                            NetworkCredential theNetworkCredential = new NetworkCredential("yyahaya@cac.gov.ng", "@87.Com#");
                            CredentialCache theNetcache = new CredentialCache();
                            theNetcache.Add(new Uri(@"\\10.0.8.225"), "Basic", theNetworkCredential);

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
                            if (docType2.SelectedItem.ToString() == "Miscellaneous")
                            {
                                IronPdf.ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + "\\" + miscFile + ".pdf");
                            }
                            else
                                IronPdf.ImageToPdfConverter.ImageToPdf(ImageFiles, IronPdf.Imaging.ImageBehavior.FitToPageAndMaintainAspectRatio).SaveAs(subdir + "\\" + folder + ".pdf");

                            //Now save data, archive document, and Reset Forms
                            MessageBox.Show(docType2.SelectedItem.ToString() + " for " + bnName2.Text + " has been successfully archived", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    else
                    {
                        MessageBox.Show("Activity Data not captured.", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            global::KODAKSCANSDK.Program.ScanEvent -= PictureBox1_Click;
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

        private void stampDocument_Click(object sender, EventArgs e)
        {
            bwQRCode.RunWorkerAsync();
            //progressBar1.Style = ProgressBarStyle.Marquee;
        }

        private void bwQRCode_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                PdfDocument pdf = PdfDocument.FromFile(@"C:\\Archives\\BN\\BN 123456\\sample.pdf");
                GeneratedBarcode genBCode = IronBarCode.QRCodeWriter.CreateQrCode("Requsted by: FIRS | " + bnNumber.Text + " | " + DateTime.Now.ToString("yyyyMMddHHmmssffff") + " | Pages: " + pdf.PageCount, 87, QRCodeWriter.QrErrorCorrectionLevel.Medium, 4);
                //genBCode.AddAnnotationTextBelowBarcode("FIRS");
                // genBCode.AddAnnotationTextAboveBarcode("For FIRS");
                genBCode.ChangeBackgroundColor(Color.Transparent);
                genBCode.ChangeBarCodeColor(Color.Black);
                genBCode.SaveAsPng(@"C:\\Archives\\BN\\BN 123456\\MyQR.png");
                //bwQRCode.ReportProgress(25);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void bwQRCode_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }
        private void bwQRCode_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (File.Exists(@"C:\\Archives\\BN\\BN 123456\\MyQR.png"))
            {
                PdfDocument pdf = PdfDocument.FromFile(@"C:\\Archives\\BN\\BN 123456\\sample.pdf");
                int h = pdf.PageCount;
                var QRCodeStamp = new IronPdf.Editing.HtmlStamp()
                {
                    Html = "&nbsp;&nbsp;<img src='file:/C:/Archives/BN/BN 123456/MyQR.Png' style='position: relative; top: -10px' />",
                    //Width = 1,
                    //Height = 1,
                    Opacity = 100,
                    ZIndex = IronPdf.Editing.HtmlStamp.StampLayer.OnTopOfExistingPDFContent
                };
                QRCodeStamp.Location = StampLocation.BottomLeft;
                pdf.StampHTML(QRCodeStamp);
                //bwQRCode.ReportProgress(50);

                var DateStamp = new IronPdf.Editing.HtmlStamp()
                {
                    Html = "<label style='font-size:10px; position: relative; top: -5px; right: 0px'>&nbsp; &nbsp;Date issued: " + DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss") + "</label>",
                };
                DateStamp.Location = StampLocation.BottomLeft;
                pdf.StampHTML(DateStamp);

                var orgStamp = new IronPdf.Editing.HtmlStamp()
                {
                    Html = "<label style='font-size:10px; position: relative; top: 6px; right: 0px'>&nbsp; &nbsp;Requested by: FIRS </label>",
                };
                orgStamp.Location = StampLocation.BottomLeft;
                pdf.StampHTML(orgStamp);

                var CTCStamp = new IronPdf.Editing.HtmlStamp()
                {
                    Html = "<img src='file:/C:/Twain/ctc_stamp.png' width = '300' height = '110' />",
                    Opacity = 100,
                    ZIndex = IronPdf.Editing.HtmlStamp.StampLayer.OnTopOfExistingPDFContent
                };
                CTCStamp.Location = StampLocation.BottomLeft;
                CTCStamp.Width = 26;
                CTCStamp.Height = 32;
                pdf.StampHTML(CTCStamp);
                //bwQRCode.ReportProgress(100);
                pdf.SaveAs(@"C:\\Archives\\BN\\BN 123456\\stamped.pdf");
                MessageBox.Show("E-Stamping Successfully Done.", "Document Stamping", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("QR Code not Generated");
            }
        }

        private void resetForm1_Click(object sender, EventArgs e)
        {
            reset_form1();
        }

        private void deleteAllBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete every document scanned (now)?", "Deletion Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                DeleteAll();
            }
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

        private void reset_form1()
        {
            bnName.Text = bnNumber.Text = bnMisc.Text = null;
            bnDocType.ResetText();
            bnName.Enabled = bnNumber.Enabled = bnRegDate.Enabled = bnDocType.Enabled = true;
            scannerList.SelectedItem = "";
            frontRadio.Checked = rearRadio.Checked = duplexRadio.Checked = pagesCheckBox.Checked = false;
            settingsGroupBox.Enabled = false;
            editControlsGroupBox.Enabled = false;
            DeleteAll();
        }

        private void reset_form2()
        {
            bnNumber2.Enabled = true;
            bnNumber2.Text = null;
            bnName2.Text = null;
            bnName2.Enabled = false;
            searchBNBtn.Enabled = true;
            docType2.ResetText();
            docType2.Enabled = false;
            bnMisc2.Text = null;
            bnMisc2.Enabled = false;
            proceedBtn2.Enabled = false;
            scannerList.SelectedItem = "";
            frontRadio.Checked = rearRadio.Checked = duplexRadio.Checked = pagesCheckBox.Checked = false;
            settingsGroupBox.Enabled = false;
            editControlsGroupBox.Enabled = false;
            DeleteAll();
        }

        private void rearRadio_CheckedChanged(object sender, EventArgs e)
        {
            m_szPaperSource = "2";
        }

        private void frontRadio_CheckedChanged(object sender, EventArgs e)
        {
            m_szPaperSource = "1";
        }

        private void duplexRadio_CheckedChanged(object sender, EventArgs e)
        {
            m_szPaperSource = "3";
        }
        private SecureString ConvertToSecureString(string password)
        {
            if (password == null)
                throw new ArgumentNullException("password");

            var securePassword = new SecureString();

            foreach (char c in password)
                securePassword.AppendChar(c);

            securePassword.MakeReadOnly();
            return securePassword;
        }
    }
}
