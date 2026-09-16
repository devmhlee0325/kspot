using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Views.Abstract
{
    interface IDashboardView
    {
        ChartControl barChart { get; set; }
        ChartControl curUsePieChart { get; set; }
        LabelControl lb01 { get; set; }
        LabelControl lb02 { get; set; }
        LabelControl lb03 { get; set; }
        LabelControl lb04 { get; set; }
        SchedulerControl schedulerControl { get; set; }

        event EventHandler LoadView;
    }
}
