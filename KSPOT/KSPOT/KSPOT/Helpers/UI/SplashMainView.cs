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
    public partial class SplashMainView : SplashScreen
    {
        public SplashMainView()
        {
            InitializeComponent();
            this.TopLevel = true;

            // 임시 처리
            //this.labelCopyright.Text = "Copyright © 1998-" + DateTime.Now.Year.ToString();
            //this.labelCopyright.Text = "Copyright© " + DateTime.Now.Year.ToString();
            //this.peLogo.Visible = false;
            //this.labelCopyright.Text = "Copyright © CHEM.I.NET CO.,LTD. ALL RIGHTS RESERVED.";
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
        }

        #endregion

        public enum SplashScreenCommand
        {
            SetProgress,
            SetLabel,
            Command,
        }
    }
}