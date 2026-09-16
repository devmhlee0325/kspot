using DevExpress.XtraEditors;
using System;

namespace KSPOT.Views.Abstract
{
    interface IMaterialAddView
    {
        TextEdit tbDescCode { get; set; }
        TextEdit tbDescEng { get; set; }
        ColorPickEdit colorBoxEdit { get; set; }
        SimpleButton btnOK { get; set; }
        string materialCode { get; set; }

        event EventHandler btnAddClick;
    }
}
