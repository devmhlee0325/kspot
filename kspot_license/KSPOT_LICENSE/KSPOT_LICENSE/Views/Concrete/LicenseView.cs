using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraTab;
using KSPOT_LICENSE.Presenters;
using KSPOT_LICENSE.Views.Abstract;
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
    public partial class LicenseView : XtraUserControl, ILicenseView
    {
        public GridControl gridControl
        {
            get { return gridControl1; }
            set { gridControl1 = value; }
        }
        public GridView gridView
        {
            get { return gridView1; }
            set { gridView1 = value; }
        }
        public GridControl completeGridControl
        {
            get { return gridControl2; }
            set { gridControl2 = value; }
        }
        public GridView completeGridView
        {
            get { return gridView2; }
            set { gridView2 = value; }
        }
        public GridControl trialGridControl
        {
            get { return gridControl3; }
            set { gridControl3 = value; }
        }
        public GridView trialGridView
        {
            get { return gridView3; }
            set { gridView3 = value; }
        }
        public GridControl noneGridControl
        {
            get { return gridControl4; }
            set { gridControl4 = value; }
        }
        public GridView noneGridView
        {
            get { return gridView4; }
            set { gridView4 = value; }
        }
        public SimpleButton btnSendEmail
        {
            get { return BtnSendMail; }
            set { BtnSendMail = value; }
        }
        public LicenseView()
        {
            InitializeComponent();

            new LicensePresenter(this);
        }

        public event EventHandler LoadView;
        public event EventHandler UpdateView;
        public event EventHandler RowInfoShowEvent;
        public event EventHandler ExcelDownloadEvent;
        public event EventHandler SendEmailEvent;
        public event EventHandler RowClickEvent;
        public event TabPageChangedEventHandler TabPageChangedEvent;
        public event KeyEventHandler ClipboardEvent;
        private void LicenseView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }
        private void gridControl1_KeyDown(object sender, KeyEventArgs e)
        {
            // Control + C 복사 기능
            if (e.Control && e.KeyCode == Keys.C)
            {
                Clipboard.SetText(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.FocusedColumn).ToString());
                e.Handled = true;
            }
        }
        internal new void Update()
        {
            if (UpdateView != null)
                UpdateView(this, null);
        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            if (RowClickEvent != null)
                RowClickEvent(sender, e);
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            if (RowInfoShowEvent != null)
                RowInfoShowEvent(sender, e);
        }

        private void BtnExcelDownload_Click(object sender, EventArgs e)
        {
            if (ExcelDownloadEvent != null)
                ExcelDownloadEvent(sender, e);
        }

        private void BtnSendMail_Click(object sender, EventArgs e)
        {
            if (SendEmailEvent != null)
                SendEmailEvent(sender, e);
        }

        private void xtraTabControl1_SelectedPageChanged(object sender, DevExpress.XtraTab.TabPageChangedEventArgs e)
        {
            if (TabPageChangedEvent != null)
                TabPageChangedEvent(sender, e);
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control && e.KeyCode==Keys.C)
            {
                if (ClipboardEvent != null)
                    ClipboardEvent(sender, e);
            }
        }

        private void gridView2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                if (ClipboardEvent != null)
                    ClipboardEvent(sender, e);
            }
        }

        private void gridView3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                if (ClipboardEvent != null)
                    ClipboardEvent(sender, e);
            }
        }

        private void gridControl4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                if (ClipboardEvent != null)
                    ClipboardEvent(sender, e);
            }
        }
    }
}
