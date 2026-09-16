using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using KSPOT_LICENSE.Helpers.Database;
using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Helpers;
using DevExpress.XtraEditors;
using KSPOT_LICENSE.Views.Abstract;
using KSPOT_LICENSE.Presenters;
using DevExpress.XtraTab;
using DevExpress.XtraBars;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class MainForm : XtraForm//, IMainView
    {
        public XtraTabPage tabPageDashboard
        {
            get { return xtraTabPage4; }
            set { xtraTabPage4 = value; }
        }
        public XtraTabPage tabPageLicense
        {
            get { return xtraTabPage1; }
            set { xtraTabPage1 = value; }
        }
        public XtraTabPage tabPageCustomer
        {
            get { return xtraTabPage2; }
            set { xtraTabPage2 = value; }
        }
        public XtraTabPage tabPageAdmin
        {
            get { return xtraTabPage3; }
            set { xtraTabPage3 = value; }
        }

        public MainForm()
        {
            InitializeComponent();

            //new MainPresenter(this);
        }

        public event EventHandler LoadView;

        public event ItemClickEventHandler Item21Click;
        public event ItemClickEventHandler Item22Click;
        public event ItemClickEventHandler Item23Click;
        public event ItemClickEventHandler Item24Click;
        public event ItemClickEventHandler Item01Click;
        public event ItemClickEventHandler Item02Click;
        public event ItemClickEventHandler Item04Click;

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);


            if (GlobalVariable.isOffline == true)
            {
                barButtonItem23.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;                
            }
            else
            {
                barButtonItem23.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;                
            }

#if !DEBUG
            //관리자 권한 체크
            if(GlobalVariable.userRoleCode == "UR001")
            {
                xtraTabControl1.TabPages[3].PageVisible = true;
                barSubItem4.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;  
            }
            else
            {
                xtraTabControl1.TabPages[3].PageVisible = false;
                barSubItem4.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;  
            }
#endif
        }

        private void barButtonItem21_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (Item21Click != null)
                Item21Click(sender, e);
        }

        private void barButtonItem22_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (Item22Click != null)
                Item22Click(sender, e);
        }

        private void barButtonItem23_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (Item23Click != null)
                Item23Click(sender, e);
        }

        private void barButtonItem24_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (Item24Click != null)
                Item24Click(sender, e);
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (Item01Click != null)
                Item01Click(sender, e);
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (Item02Click != null)
                Item02Click(sender, e);
        }

        private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (Item04Click != null)
                Item04Click(sender, e);
        }
    }
}
