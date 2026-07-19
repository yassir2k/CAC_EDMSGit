using System;
using System.Windows.Forms;


namespace CAC_EDMS
{
    static class Program
    {
        public static bool Status { get; set; }
        public static string user_name { get; set; }
        public static string user_full_name { get; set; }
        public static string user_password { get; set; }
        public static string role { get; set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main()
        {
            //IronPdf.Installation.LinuxAndDockerDependenciesAutoConfig = false;
            //IronPdf.Installation.ChromeGpuMode = IronPdf.Engines.Chrome.ChromeGpuModes.Disabled;
            //IronPdf.Installation.DefaultRenderingEngine = IronPdf.Rendering.PdfRenderingEngine.Chrome;
            IronPdf.Logging.Logger.EnableDebugging = true;
            IronPdf.Logging.Logger.LogFilePath = "Default.log"; //May be set to a directory name or full file
            IronPdf.Logging.Logger.LoggingMode = IronPdf.Logging.Logger.LoggingModes.All;
            IronPdf.License.LicenseKey = "IRONPDF.YYAHAYA.10424-11EE21E7F0-EW34MSZ7CZGB2-WYIP64JBM7VQ-KPYAOPEDJB3D-FFMQK5AFCMAH-KR37NT46TWSB-VARECJ-TQIEGUF4LLSHUA-DEPLOYMENT.TRIAL-XABXP3.TRIAL.EXPIRES.30.SEP.2022";
            IronBarCode.License.LicenseKey = "IRONBARCODE.YYAHAYA.892-58EB1D26B5-ADFB6PMI44WUUYO-KGNXJW5UIZCG-6FVAJOWXU3OG-KBERUCQVCFSR-OVTOPUWNHS2Q-YP7KXN-TDT2B7RULLSHUA-DEPLOYMENT.TRIAL-FIXSYG.TRIAL.EXPIRES.30.SEP.2022";
            var MyTempPath = @"C:\Twain\tmp";
            Environment.SetEnvironmentVariable("TEMP", MyTempPath, EnvironmentVariableTarget.Process);
            Environment.SetEnvironmentVariable("TMP", MyTempPath, EnvironmentVariableTarget.Process);
            // Set IronPDF Temp Path
            IronPdf.Installation.TempFolderPath = System.IO.Path.Combine(MyTempPath, "IronPdf");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new loginForm());
            if (Status)
            {
                // MainForm is defined elsewhere
                Application.Run(new mainForm());
            }

        }
    }
}
