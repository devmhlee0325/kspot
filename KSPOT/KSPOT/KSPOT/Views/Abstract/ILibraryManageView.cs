using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Views.Abstract
{
    interface ILibraryManageView
    {
        DevExpress.XtraEditors.ImageListBoxControl materialImageListBox { get; set; }
        DevExpress.XtraEditors.ListBoxControl spectrumFileListBox { get; set; }
        DevExpress.XtraGrid.GridControl spectrumCoordinateGridControl { get; set; }
        DevExpress.XtraGrid.Views.Grid.GridView spectrumCoordinateGridView { get; set; }
        DevExpress.XtraCharts.ChartControl spectrumChartControl { get; set; }

        event EventHandler LoadView;
        event EventHandler MaterialSelectEvent;
        event EventHandler SpectrumFileSelectEvent;
        event EventHandler MaterialAddEvent;
        event EventHandler MaterialEditEvent;
        event EventHandler MaterialRemoveEvent;
        event EventHandler FileAddEvent;
        event EventHandler FileEditEvent;
        event EventHandler FileRemoveEvent;
    }
}
