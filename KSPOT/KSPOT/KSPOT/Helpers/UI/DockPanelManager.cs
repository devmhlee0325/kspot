using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraBars.Docking;

namespace KSPOT.Helpers.UI
{
    class DockPanelManager
    {
        public void initDockManager(DockManager manager)
        {
            manager.DockingOptions.ShowAutoHideButton = false;
            manager.DockingOptions.ShowCloseButton = false;
            manager.DockingOptions.ShowMaximizeButton = false;
            manager.DockingOptions.ShowMinimizeButton = false;
            manager.DockingOptions.FloatOnDblClick = false;
            manager.DockingOptions.ShowCaptionImage = true; // 아이콘 표시

            manager.StartDocking += (sender, e) => { e.Cancel = true; };
            manager.PopupMenuShowing += (sender, e) => { e.Cancel = true; };
        }
    }
}
