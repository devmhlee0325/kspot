using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KSPOT.Helpers.UI
{
    public partial class SplashAnalysisView : SplashScreen
    {
        private PythonExecute pyDotNet;
        public SplashAnalysisView()
        {
            InitializeComponent();
            //this.labelCopyright.Text = "Copyright © 1998-" + DateTime.Now.Year.ToString();
            pyDotNet = PythonExecute.Instance;
            Btn_Abort.Enabled = false;
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);

            // update progress and label
            SplashScreenCommand command = (SplashScreenCommand)cmd;
            if (command == SplashScreenCommand.SetProgress)
            {
                int pos = (int)arg;
                progressBarControl.EditValue = pos;
            }
            if (command == SplashScreenCommand.SetLabel)
            {
                string str = (string)arg;
                labelStatus.Text = str;
            }
            if (command == SplashScreenCommand.isAbortButton)
            {
                bool flag = (bool)arg;
                Btn_Abort.Enabled = flag;
            }
        }
        #endregion

        public enum SplashScreenCommand
        {
            SetProgress,
            SetLabel,
            Command,
            isAbortButton,
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Btn_Abort.Enabled = false;
            DevExpressHelper.LoadingScreen.Text("It's on aborting. Please wait a moment.");
            pyDotNet.stopAIResult(sender, e);
        }
    }
}