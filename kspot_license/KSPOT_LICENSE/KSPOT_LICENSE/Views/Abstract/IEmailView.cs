using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Views.Abstract
{
    interface IEmailView
    {
        string[] prodNums { get; set; }
        TextEdit tbTitle { get; set; }
        TextEdit tbSender { get; set; }
        TokenEdit tkReceiver { get; set; }
        TokenEdit tkReference { get; set; }
        HtmlContentControl htmlContent { get; }

        event EventHandler SendEmailEvent;
    }
}
