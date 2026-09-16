using DevExpress.XtraEditors;
using KSPOT_LICENSE.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class ClientAddView : DevExpress.XtraEditors.XtraForm
    {
        public ClientAddView()
        {
            InitializeComponent();

            Setup();
        }

        private void Setup()
        {
            ControlSet();
        }
        private void ControlSet()
        {
            luClient.Properties.NullText = "거래처 선택";
            luClient.Properties.ShowHeader = false;

            luProdType.Properties.NullText = "품목 선택";
            luProdType.Properties.ShowHeader = false;
        }

        private void LookupEditDataSet()
        {
            DataTable dt = ClientModel.loadClientLookUpItem();
            if (dt != null && dt.Rows.Count > 0)
            {
                luClient.Properties.DataSource = dt;
                luClient.Properties.ValueMember = "client_uid";
                luClient.Properties.DisplayMember = "client_nm";
                luClient.Properties.PopulateColumns();
                luClient.Properties.Columns["client_uid"].Visible = false;
                //luClient.Properties.Columns[2].Visible = false;
                //luClient.Properties.Columns[3].Visible = false;
            }

            dt = LicenseModel.loadProdTypeList();
            if (dt != null && dt.Rows.Count > 0)
            {
                luProdType.Properties.DataSource = dt;
                luProdType.Properties.ValueMember = "cd";
                luProdType.Properties.DisplayMember = "cd_desc_ko";
                luProdType.Properties.PopulateColumns();
                luProdType.Properties.Columns["cd"].Visible = false;
                luProdType.Properties.Columns["cd_desc_en"].Visible = false;
            }
        }

        public delegate void AddRowEvent(string clientCm, string prodType, string prodVer, string licenseCnt);
        public event AddRowEvent sndAddRowEvent;

        private void ClientAddView_Load(object sender, EventArgs e)
        {
            LookupEditDataSet();
        }

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            //if (sndAddRowEvent != null)
            //{
            //    var clientCm = luClient.EditValue;
            //    var prodType = luProdType.EditValue;
            //    string prodVer = tbMainVer.Text + " " + tbDetailVer.Text;
            //    string licenseCnt = tbCount.Text;

            //    if(clientCm != null && prodType != null)
            //    {
            //        sndAddRowEvent(clientCm.ToString(), prodType.ToString(), prodVer, licenseCnt);
            //        this.Close();
            //    }
            //    else
            //    {

            //    }
            //}
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region 단축키
        // ESC 키로 Form 종료
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion
    }
}