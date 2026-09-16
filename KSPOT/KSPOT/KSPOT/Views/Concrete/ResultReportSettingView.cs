using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DevExpress.XtraReports.UI;
using KSPOT.Views.Abstract;
using KSPOT.Presenters;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid;

namespace KSPOT.Views.Concrete
{
    public partial class ResultReportSettingView : XtraForm, IResultReportSettingView
    {
        private readonly IAnalysisDataView _view;
        string imagePath = GlobalVariable.LOGO_PATH;

        private bool[] _isCheckedFiles { get; set; }
        private bool[] _isSelectedItems { get; set; }
        private int _intIntervalSize { get; set; }
        private bool[] _isSelectedTypes { get; set; }

        public bool[] isCheckedFiles
        {
            get { return _isCheckedFiles; }
            set { _isCheckedFiles = value; }
        }
        public bool[] isSelectedItems
        {
            get { return _isSelectedItems; }
            set { _isSelectedItems = value; }
        }
        public int intIntervalSize
        {
            get { return _intIntervalSize; }
            set { _intIntervalSize = value; }
        }
        public bool[] isSelectedTypes
        {
            get { return _isSelectedTypes; }
            set { _isSelectedTypes = value; }
        }

        public CheckedListBoxControl fileListBox
        {
            get { return checkedListBoxControl1; }
            set { checkedListBoxControl1 = value; }
        }
        public CheckEdit CheckEdit1
        {
            get { return checkEdit1; }
        }
        public CheckEdit CheckEdit2
        {
            get { return checkEdit2; }
        }
        public CheckEdit CheckEdit3
        {
            get { return checkEdit3; }
        }
        public CheckEdit CheckEdit4
        {
            get { return checkEdit4; }
        }
        public CheckEdit CheckEdit5
        {
            get { return checkEdit5; }
        }
        public TextEdit IntervalSizeBox
        {
            get { return textEdit1; }
        }
        public CheckEdit CheckEdit31
        {
            get { return checkEdit31; }
        }
        public CheckEdit CheckEdit32
        {
            get { return checkEdit32; }
        }
        public CheckEdit CheckEdit33
        {
            get { return checkEdit33; }
        }
        public TextEdit CoverTitle
        {
            get { return textEdit2; }
            set { textEdit2 = value; }
        }
        public TextEdit SubTitle01
        {
            get { return textEdit3; }
            set { textEdit3 = value; }
        }
        public TextEdit SubTitle02
        {
            get { return textEdit4; }
            set { textEdit4 = value; }
        }
        public TextEdit SubTitle03
        {
            get { return textEdit5; }
            set { textEdit5 = value; }
        }
        public TextEdit SubTitle04
        {
            get { return textEdit6; }
            set { textEdit6 = value; }
        }
        public TextEdit SubTitle05
        {
            get { return textEdit7; }
            set { textEdit7 = value; }
        }
        public TextEdit SubTitle06
        {
            get { return textEdit8; }
            set { textEdit8 = value; }
        }

        public ResultReportSettingView(IAnalysisDataView view)
        {
            InitializeComponent();

            _view = view;
        }
        public ResultReportSettingView Run()
        {
            new ResultReportSettingPresenter(_view, this);
            return this;
        }
        //public ResultReportSettingView(bool[] checkedFiles, bool[] selectedItems)
        //{
        //    InitializeComponent();

        //    isCheckedFiles = checkedFiles;
        //    isSelectedItems = selectedItems;
        //    new ResultReportSettingPresenter(this);
        //}

        public event EventHandler LoadView;
        public event EventHandler ShowReportClick;

        public delegate void ShowReportEvent(CheckedListBoxControl chkList);
        //public event ShowReportEvent sndShowReportEvent;
        private void ResultReportSettingView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void simpleButton_closeForm_Click(object sender, EventArgs e)
        {
            // close thie form
            DialogResult = DialogResult.Cancel;
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            if (ShowReportClick != null)
                ShowReportClick(sender, e);
        }

        public void showReport()
        {
            //sndShowReportEvent(fileListBox);

            // close this form
            DialogResult = DialogResult.OK;
        }

        #region checkedListBox 순서 변경 관련 함수
        Point p = Point.Empty;
        private void checkedListBoxControl1_MouseDown(object sender, MouseEventArgs e)
        {
            CheckedListBoxControl c = sender as CheckedListBoxControl;
            p = new Point(e.X, e.Y);

            int selectedIndex = c.IndexFromPoint(p);
            if (selectedIndex == -1)
            {
                p = Point.Empty;
            }
        }
        private void checkedListBoxControl1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                if ((p != Point.Empty) && ((Math.Abs(e.X - p.X) > SystemInformation.DragSize.Width) || (Math.Abs(e.Y - p.Y) > SystemInformation.DragSize.Height)))
                    checkedListBoxControl1.DoDragDrop(sender, DragDropEffects.Move);
        }
        private void checkedListBoxControl1_DragDrop(object sender, DragEventArgs e)
        {
            CheckedListBoxControl listBox = sender as CheckedListBoxControl;
            Point newPoint = new Point(e.X, e.Y);
            newPoint = listBox.PointToClient(newPoint);
            int selectedIndex = listBox.IndexFromPoint(newPoint);
            int prevIndex = checkedListBoxControl1.IndexFromPoint(p);

            object item = checkedListBoxControl1.Items[prevIndex];
            checkedListBoxControl1.Items.RemoveAt(prevIndex);
            if (selectedIndex == -1)
                listBox.Items.Add(item);
            else
                listBox.Items.Insert(selectedIndex, item);
        }
        private void checkedListBoxControl1_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }
        #endregion
    }
}