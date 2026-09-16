using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Views.Abstract
{
    interface ISpectrumFileEditView
    {
        TextEdit tbMaterialCode { get; set; }
        TextEdit tbFileName { get; set; }
        GridControl spectrumCoordinateGridControl { get; set; }
        string matetrialCode { get; set; }
        string sptSeq { get; set; }

        event EventHandler LoadView;
        event EventHandler btnEditClick;        
    }
}
