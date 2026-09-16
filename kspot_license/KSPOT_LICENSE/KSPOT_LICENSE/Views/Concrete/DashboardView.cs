using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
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
    public partial class DashboardView : XtraUserControl, IDashboardView
    {
        public ChartControl barChart
        {
            get { return chartControl2; }
            set { chartControl2 = value; }
        }
        public ChartControl curUsePieChart
        {
            get { return chartControl1; }
            set { chartControl1 = value; }
        }
        public LabelControl lb01
        {
            get { return lbControl01; }
            set { lbControl01 = value; }
        }
        public LabelControl lb02
        {
            get { return lbControl02; }
            set { lbControl02 = value; }
        }
        public LabelControl lb03
        {
            get { return lbControl03; }
            set { lbControl03 = value; }
        }
        public LabelControl lb04
        {
            get { return lbControl04; }
            set { lbControl04 = value; }
        }
        public SchedulerControl schedulerControl
        {
            get { return schedulerControl1; }
            set { schedulerControl1 = value; }
        }
        public DashboardView()
        {
            InitializeComponent();

            new DashboardPresenter(this);
        }

        public event EventHandler LoadView;

        private void DashboardView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void schedulerControl1_EditAppointmentFormShowing(object sender, DevExpress.XtraScheduler.AppointmentFormEventArgs e)
        {
            DevExpress.XtraScheduler.SchedulerControl scheduler = ((DevExpress.XtraScheduler.SchedulerControl)(sender));
            KSPOT_LICENSE.Views.Concrete.CustomAppointmentForm form = new KSPOT_LICENSE.Views.Concrete.CustomAppointmentForm(scheduler, e.Appointment, e.OpenRecurrenceForm);
            try
            {
                //e.DialogResult = form.ShowDialog();
                //e.Handled = true;
            }
            finally
            {
                form.Dispose();
            }

        }
    }
}
