using DevExpress.XtraEditors;
using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Views.Concrete
{
    public partial class AdminUtilitiesForm : DevExpress.XtraEditors.XtraForm
    {
        public AdminUtilitiesForm()
        {
            InitializeComponent();
        }

        private void AdminUtilitiesForm_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton_OpenLogFolder_Click(object sender, EventArgs e)
        {
            // Log Folder 실행
            System.Diagnostics.Process.Start("explorer.exe", GlobalVariable.LOG_DIR);
        }
        private void simpleButton_ResetDatabase_Click(object sender, EventArgs e)
        {
            DialogResult dr = XtraMessageBox.Show("Are you sure you want to reset the database?\n(Resetting the database will delete all saved data)", "notice", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                DialogManager.deleteDirectory(SQLiteSingleton.Instance.RESOURCE_DIR);

                // 데이터베이스가 초기화 되었습니다 프로그램을 종료합니다
                XtraMessageBox.Show("The database has been reset.\nThe program is closing.", "notice");
                Environment.Exit(0);
            }
        }
    }
}