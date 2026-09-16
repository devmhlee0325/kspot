using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Views.Abstract
{
    //interface IMainView
    //{
    //    XtraTabPage tabPageDashboard { get; set; }
    //    XtraTabPage tabPageLicense { get; set; }
    //    XtraTabPage tabPageCustomer { get; set; }
    //    XtraTabPage tabPageAdmin { get; set; }

    //    event EventHandler LoadView;
    //    event ItemClickEventHandler Item21Click;
    //    event ItemClickEventHandler Item22Click;
    //    event ItemClickEventHandler Item23Click;
    //    event ItemClickEventHandler Item24Click;
    //    event ItemClickEventHandler Item01Click;
    //    event ItemClickEventHandler Item02Click;
    //    event ItemClickEventHandler Item04Click;
    //}
    interface IMainView
    {
        PanelControl mainPanel { get; set; }

        event EventHandler LoadView;
        event ItemClickEventHandler HomeClick;
        event ItemClickEventHandler LicenseClick;
        event ItemClickEventHandler LicenseDownloadClick;
        event ItemClickEventHandler OnlineNewLicenseClick;
        event ItemClickEventHandler OfflineNewLicenseClick;
        event ItemClickEventHandler UserClick;
        event ItemClickEventHandler NewUserClick;
        event ItemClickEventHandler ClientClick;
        event ItemClickEventHandler OrderClick;
    }
}
