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

using KSPOT.Views.Abstract;
using KSPOT.Presenters;

namespace KSPOT.Views.Concrete
{
    public partial class LibraryManageView : DevExpress.XtraEditors.XtraUserControl, ILibraryManageView
    {
        internal LibraryManagePresenter libraryManagePresenter;

        public ImageListBoxControl materialImageListBox
        {
            get { return imageListBoxControl1; }
            set { imageListBoxControl1 = value; }
        }
        public ListBoxControl spectrumFileListBox
        {
            get { return listBoxControl2; }
            set { listBoxControl2 = value; }
        }
        public DevExpress.XtraGrid.GridControl spectrumCoordinateGridControl
        {
            get { return gridControl1; }
            set { gridControl1 = value; }
        }
        public DevExpress.XtraGrid.Views.Grid.GridView spectrumCoordinateGridView
        {
            get { return gridView1; }
            set { gridView1 = value; }
        }
        public DevExpress.XtraCharts.ChartControl spectrumChartControl
        {
            get { return chartControl1; }
            set { chartControl1 = value; }
        }

        public LibraryManageView()
        {
            InitializeComponent();

            libraryManagePresenter = new LibraryManagePresenter(this);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
        }

        public event EventHandler LoadView;
        public event EventHandler MaterialSelectEvent;
        public event EventHandler SpectrumFileSelectEvent;
        public event EventHandler MaterialAddEvent;
        public event EventHandler MaterialEditEvent;
        public event EventHandler MaterialRemoveEvent;
        public event EventHandler FileAddEvent;
        public event EventHandler FileEditEvent;
        public event EventHandler FileRemoveEvent;

        private void LibraryManageView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void imageListBoxControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MaterialSelectEvent != null)
                MaterialSelectEvent(sender, e);
        }

        private void listBoxControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SpectrumFileSelectEvent != null)
                SpectrumFileSelectEvent(sender, e);
        }

        private void btn_MaterialAdd_Click(object sender, EventArgs e)
        {
            if (MaterialAddEvent != null)
                MaterialAddEvent(sender, e);
        }

        private void btn_MaterialEdit_Click(object sender, EventArgs e)
        {
            if (MaterialEditEvent != null)
                MaterialEditEvent(sender, e);
        }

        private void btn_MaterialRemove_Click(object sender, EventArgs e)
        {
            if (MaterialRemoveEvent != null)
                MaterialRemoveEvent(sender, e);
        }

        private void btn_FileAdd_Click(object sender, EventArgs e)
        {
            if (FileAddEvent != null)
                FileAddEvent(sender, e);
        }

        private void btn_FileEdit_Click(object sender, EventArgs e)
        {
            if (FileEditEvent != null)
                FileEditEvent(sender, e);
        }

        private void btn_FileRemove_Click(object sender, EventArgs e)
        {
            if (FileRemoveEvent != null)
                FileRemoveEvent(sender, e);
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (MaterialAddEvent != null)
                MaterialAddEvent(sender, e);
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (MaterialEditEvent != null)
                MaterialEditEvent(sender, e);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (MaterialRemoveEvent != null)
                MaterialRemoveEvent(sender, e);
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (FileAddEvent != null)
                FileAddEvent(sender, e);
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (FileEditEvent != null)
                FileEditEvent(sender, e);
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (FileRemoveEvent != null)
                FileRemoveEvent(sender, e);
        }
    }
}
