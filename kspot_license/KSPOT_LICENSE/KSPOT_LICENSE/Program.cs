using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using KSPOT_LICENSE.Views.Concrete;

namespace KSPOT_LICENSE
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new MainForm());

#if !DEBUG
            Login view = new Login();
            var result = view.ShowDialog();
            if (result == DialogResult.OK)
            {
                //계정 권한 레벨 체크
                if (GlobalVariable.isOffline == false)
                {
                    if (view.userRoleCm != null)
                        GlobalVariable.userRoleCode = view.userRoleCm;
                }
                Application.Run(new MainView());
            }
#else
            Application.Run(new MainView());
#endif
        }
    }
}
