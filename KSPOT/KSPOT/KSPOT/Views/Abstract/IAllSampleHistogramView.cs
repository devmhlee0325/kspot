using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using KSPOT.Views.Concrete;
using System;

namespace KSPOT.Views.Abstract
{
    interface IAllSampleHistogramView
    {
        int projSeq { get; set; }
        string classSeq { get; set; }
        string materialName { get; set; }
        ChartControl histogramChart { get; set; }
        DockManager dockManager { get; set; }
        ListBoxControl classBox { get; set; }
        ImageListBoxControl materialBox { get; set; }
        BarEditItem sizeRange { get; set; }

        event EventHandler LoadView;
        event EventHandler MaterialBoxSelectedValueChanged;
        event EventHandler ClassSelectedValueChanged;
        event EventHandler SizeRangeEditValueChanged;
    }
}
