
using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Utils.Layout;

namespace KSPOT.Views.Abstract
{
    interface IThemeInfoView
    {
        XtraForm thisForm { get; }
        TablePanel tablePanel { get; set; }
        FlowLayoutPanel controlFlowPanel { get; set; }
        string ProjectId { get; set; }
        TextEdit ProjectName { get; set; }
        TextEdit ProjectObj { get; set; }
        MemoEdit ProjectRemark { get; set; }
        LookUpEdit ItemClassBox { get; set; }
        LookUpEdit ItemDetailBox { get; set; }

        event EventHandler LoadView;
        event EventHandler BtnSaveClick;
    }
}
