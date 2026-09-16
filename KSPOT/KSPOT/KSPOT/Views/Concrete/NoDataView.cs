using DevExpress.XtraCharts;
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

namespace KSPOT.Views.Concrete
{
    public partial class NoDataView : DevExpress.XtraEditors.XtraUserControl
    {
        public NoDataView()
        {
            InitializeComponent();
            labelControl1.Font = Helpers.FontManager.customFont(12, Helpers.ExtFontStyle.SemiBold);
        }

        public NoDataView(string text)
        {
            InitializeComponent();
            labelControl1.Text = text;
            labelControl1.Font = Helpers.FontManager.customFont(12, Helpers.ExtFontStyle.SemiBold);
        }

        internal void initializeView(object parent)
        {
            if (parent.GetType() == typeof(UserControl))
                ((UserControl)parent).Controls.Add(this);
            else if (parent.GetType() == typeof(ChartControl))
                ((ChartControl)parent).Controls.Add(this);
            this.Dock = DockStyle.Fill;
            visibleView(false);
        }
        internal void initializeView(UserControl parent)
        {
            parent.Controls.Add(this);
            this.Dock = DockStyle.Fill;
            visibleView(false);
        }
        internal void visibleView(bool isView = true)
        {
            this.Visible = isView;
            if (isView == true)
                this.BringToFront();
            if (isView == false)
                this.SendToBack();
        }
    }
}
