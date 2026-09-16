using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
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
    public partial class SampleInfoView : XtraForm, ISampleInfoView
    {
        public int themeSeq { get; set; }
        public string dataSeq { get; set; }
        //public TextEdit tbDataName { get { return textEdit1; } set { textEdit1 = value; } }
        public TextEdit tbSampleName { get { return textEdit1; } set { textEdit1 = value; } }
        public TextEdit tbObjective { get { return textEdit2; } set { textEdit2 = value; } }
        public TextEdit tbSampleRemark { get { return textEdit3; } set { textEdit3 = value; } }
        public LookUpEdit cbClassification { get { return lookUpEdit1; } set { lookUpEdit1 = value; } }

        public XtraForm thisForm
        {
            get { return this; }
        }

        public GridControl dataSettingGrid
        {
            get { return gridControl1; }
            set { gridControl1 = value; }
        }
        public GridView dataSettingGridView
        {
            get { return gridView1; }
            set { gridView1 = value; }
        }
        public SimpleButton btnDelete
        {
            get { return simpleButton_deleteProject; }
            set { simpleButton_deleteProject = value; }
        }
        public SampleInfoView(int t_seq, string d_seq = null)
        {
            InitializeComponent();

            themeSeq = t_seq;
            dataSeq = d_seq;

            new SampleInfoPresenter(this);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl8.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            btnAddFile.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            btnRemoveFile.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
        }

        public event EventHandler loadView;
        public event EventHandler btnDeleteClick;
        public event EventHandler btnSaveClick;
        public event EventHandler setClassificationClick;
        public event ItemClickEventHandler btnAddFileClick;
        public event ItemClickEventHandler btnRemoveFileClick;
        public event InitNewRowEventHandler initNewRowEvent;
        private void DataSettingView_Load(object sender, EventArgs e)
        {
            if (loadView != null)
                loadView(sender, e);
        }

        private void simpleButton_deleteProject_Click(object sender, EventArgs e)
        {
            if (btnDeleteClick != null)
                btnDeleteClick(sender, e);
        }

        private void simpleButton_addProject_Click(object sender, EventArgs e)
        {
            if (btnSaveClick != null)
                btnSaveClick(sender, e);
        }

        private void simpleButton_closeForm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnAddFile_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnAddFileClick != null)
                btnAddFileClick(sender, e);
        }

        private void btnRemoveFile_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (btnRemoveFileClick != null)
                btnRemoveFileClick(sender, e);
        }

        private void gridView1_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            if (initNewRowEvent != null)
                initNewRowEvent(sender, e);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (setClassificationClick != null)
                setClassificationClick(sender, e);
        }

        private void textEdit1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (btnSaveClick != null)
                    btnSaveClick(sender, e);
            }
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