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

namespace KSPOT.Views.Concrete
{
    public partial class MainImageView : DevExpress.XtraEditors.XtraUserControl, IMainImageView
    {
        public MainImageView()
        {
            InitializeComponent();

            // 데모버전일 경우 표기
            //Helpers.DemoManager.displayDemoImage(this);
        }

        public event EventHandler LoadView;
        public event EventHandler ImageClickEvent;

        private void MainImageView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void MainImageView_Click(object sender, EventArgs e)
        {
            if (ImageClickEvent != null)
                ImageClickEvent(sender, e);
        }
    }
}
