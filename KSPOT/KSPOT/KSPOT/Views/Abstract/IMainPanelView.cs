using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DevExpress.XtraEditors;

namespace KSPOT.Views.Abstract
{
    interface IMainPanelView
    {
        PanelControl sidebarPanel { get; set; }
        PanelControl contentPanel { get; set; }

        event EventHandler LoadView;
        event System.Windows.Forms.ControlEventHandler ContentViewAdded;
        event System.Windows.Forms.ControlEventHandler ContentViewRemoved;
    }
}
