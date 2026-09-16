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
using DevExpress.XtraEditors;

namespace KSPOT.Views.Concrete
{
    public partial class MainPanelView : DevExpress.XtraEditors.XtraUserControl, IMainPanelView
    {
        internal MainPanelPresenter mainPanelPresenter;

        public PanelControl sidebarPanel
        {
            get { return SidebarPanel; }
            set { SidebarPanel = value; }
        }

        public PanelControl contentPanel
        {
            get { return ContentPanel; }
            set { ContentPanel = value; }
        }

        public MainPanelView()
        {
            InitializeComponent();

            mainPanelPresenter = new MainPanelPresenter(this);
        }

        public event EventHandler LoadView;
        public event ControlEventHandler ContentViewAdded;
        public event ControlEventHandler ContentViewRemoved;
        private void MainPanelView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void ContentPanel_ControlAdded(object sender, ControlEventArgs e)
        {
            if (ContentViewAdded != null)
                ContentViewAdded(sender, e);
        }

        private void ContentPanel_ControlRemoved(object sender, ControlEventArgs e)
        {
            if (ContentViewRemoved != null)
                ContentViewRemoved(sender, e);
        }

        protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}
