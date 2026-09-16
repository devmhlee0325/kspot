using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraEditors;
using DevExpress.Utils.Layout;
using OpenCvSharp;

namespace KSPOT.Views.Abstract
{
    public interface IVisualOpenCvHeatmapView
    {
        Panel heatmapPanel { get; set; }
        Panel mosaicPanel { get; set; }
        Panel heatmapParentPanel { get; set; }
        Panel mosaicParentPanel { get; set; }
        Panel heatmapLegendPanel { get; set; }
        PanelControl diagramMenuPanel { get; set; }
        TablePanel visualTablePanel { get; set; }
        TrackBarControl bandTrackBar { get; set; }
        LabelControl bandLabelControl { get; set; }
        SimpleButton btnLoadImage { get; set; }
        SimpleButton btnDelImage { get; set; }

        string fileSeq { get; set; }
        Concrete.DiagramMenuBar diagramMenuBar { get; set; }
        Concrete.SpectrumView spectrumView { get; set; }

        event EventHandler LoadView;
        event EventHandler LoadMosaicClickEvent;
        event EventHandler DelMosaicClickEvent;
        event EventHandler BandTrackBarMouseCaptureChangedEvent;
        event EventHandler VisualTablePanelResizeEvent;

        // abstract class
        void showMultipleZoomImage(int angleNum, Rect selectRect);
        void showMultipleDrawPoint(int angleNum, OpenCvSharp.Point point, Rect selectRect);
        void showSpectrum(OpenCvSharp.Point point);
        void showMultipleWheelScroll(int angleNum, MouseEventArgs e);
        void multipleRulerClear(int angleNum);
    }
}
