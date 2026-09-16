using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Views.Abstract
{
    interface IMainView
    {
        DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm mainForm { get; } 
        DevExpress.XtraBars.BarManager barManager { get; set; }
        DevExpress.XtraBars.Bar barBottom { get; set; }
        DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl { get; set; }

        DevExpress.XtraEditors.PanelControl mainPanel { get; set; }
        event EventHandler LoadView;
        event FormClosingEventHandler CloseForm;

        event EventHandler RibbonButtonHomeEvent;
        event EventHandler RibbonButtonGoBackEvent;
        event EventHandler RibbonButtonGoForwardEvent;
        event EventHandler RibbonButtonProjectAddEvent;
        event EventHandler RibbonButtonOpenFileEvent;        
        event EventHandler RibbonButtonRunAIEvent;
        event EventHandler RibbonButtonRunLSEvent;
        event EventHandler RibbonButtonReportEvent;
        event EventHandler RibbonButtonPrintEvent;
        event EventHandler RibbonButtonPreferenceEvent;

        event EventHandler RibbonButtonRunAI20Event;
        event EventHandler RibbonButtonBatchAIEvent;
        event EventHandler RibbonButtonBatchLSEvent;
    }
}
