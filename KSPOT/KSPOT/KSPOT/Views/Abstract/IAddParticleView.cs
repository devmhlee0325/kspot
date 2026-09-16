using DevExpress.XtraEditors;
using System;

namespace KSPOT.Views.Abstract
{
    interface IAddParticleView
    {
        AnalyzeType analyzeType { get; set; }
        int dataSeq { get; set; }
        int fileSeq { get; set; }
        string anlySeq { get; set; }
        string ptcSeq { get; set; }
        TokenEditToken tokenItem { get; set; }
        LookUpEdit luMaterial { get; set; }
        TextEdit tbCentX { get; set; }
        TextEdit tbCentY { get; set; }
        TextEdit tbSize { get; set; }
        TextEdit tbArea { get; set; }
        TextEdit tbLength { get; set; }
        TextEdit tbWidth { get; set; }
        LookUpEdit luShape { get; set; }

        event EventHandler LoadView;
        event EventHandler SaveEvent;
    }
}
