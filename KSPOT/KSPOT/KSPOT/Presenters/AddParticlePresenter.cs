using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Views.Abstract;
using System;
using System.Drawing;
using static KSPOT.Models.AddParticleModel;

namespace KSPOT.Presenters
{
    class AddParticlePresenter
    {
        private readonly IAddParticleView _view;
        private AddParticleModel _model;

        public AddParticlePresenter(IAddParticleView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            InstanceSet();
            PtcSeqSet();
            PointDataSet();
            LookUpDataSet();
            DefaultValueSet();
        }
        private void InstanceSet()
        {
            _model = new AddParticleModel();
        }
        private void PtcSeqSet()
        {
            if(_view.ptcSeq == null)
            {
                string anlyClsCm = _view.analyzeType == AnalyzeType.AI ? "A" : "";
                var dataTable = _model.InitResultPtcSeq(_view.dataSeq, _view.fileSeq, anlyClsCm);
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    int seq = int.Parse(dataTable.Rows[0]["PTC_SEQ"].ToString()) + 1;
                    _view.ptcSeq = seq.ToString();
                }
            }
        }
        private void PointDataSet()
        {
            string tokenDescription = _view.tokenItem.Description;
            var desArray = tokenDescription.Split(',');
            string centX = desArray[0].Replace("X:", "").Replace("㎛", "").Trim();
            string centY = desArray[1].Replace("Y:", "").Replace("㎛", "").Trim();
            _view.tbCentX.Text = centX;
            _view.tbCentY.Text = centY;
        }

        private void LookUpDataSet()
        {
            _view.luMaterial.Properties.DataSource = _model.loadMaterialCode();
            _view.luMaterial.Properties.ValueMember = "CD";
            _view.luMaterial.Properties.DisplayMember = "CD_DESC_REP";

            _view.luShape.Properties.DataSource = _model.loadShapeCode();
            _view.luShape.Properties.ValueMember = "CD";
            _view.luShape.Properties.DisplayMember = "CD_DESC_REP";
        }

        private void LookUpDesignSet()
        {
            // 디자인 설정
            _view.luMaterial.Properties.PopulateColumns();
            _view.luMaterial.Properties.ShowHeader = false;
            _view.luMaterial.Properties.Columns[0].Visible = false;
            _view.luMaterial.ItemIndex = 0;

            _view.luShape.Properties.PopulateColumns();
            _view.luShape.Properties.ShowHeader = false;
            _view.luShape.Properties.Columns[0].Visible = false;
            _view.luShape.ItemIndex = 0;
        }

        private void DefaultValueSet()
        {
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(_view.fileSeq.ToString());
            int defaultWidth = (int)Math.Round(structs.pixel_x * 1000 * 1000, MidpointRounding.AwayFromZero);
            int defaultHeight = (int)Math.Round(structs.pixel_y * 1000 * 1000, MidpointRounding.AwayFromZero);

            _view.tbArea.Text = (defaultWidth * defaultHeight).ToString();
            _view.tbLength.Text = defaultHeight.ToString();
            _view.tbWidth.Text = defaultWidth.ToString();
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.SaveEvent += _view_SaveEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            LookUpDesignSet();
        }

        private void _view_SaveEvent(object sender, EventArgs e)
        {
            int dataSeq = _view.dataSeq;
            int fileSeq = _view.fileSeq;
            string anlyClsCm = _view.analyzeType == AnalyzeType.AI ? "A" : "";
            string material = _view.luMaterial.EditValue.ToString();
            //string point = _view.tokenItem.Value.ToString().Replace("{X=","").Replace("Y=", " ").Replace("}", "");
            var point = (Point)_view.tokenItem.Value;
            string shape = _view.luShape.EditValue.ToString();

            //Particle ptc_seq init
            var dataTable = _model.InitPtcSeq(_view.dataSeq, _view.fileSeq, anlyClsCm, material);
            if (dataTable != null)
            {
                int pointSeq = 0;
                string newPoint = $"{point.Y}, {point.X}";

                if (dataTable.Rows.Count > 0)
                    pointSeq = int.Parse(dataTable.Rows[0]["PTC_SEQ"].ToString()) + 1;
                else
                {
                    dataTable = _model.InitPtcSeq(_view.dataSeq, _view.fileSeq, anlyClsCm);
                    pointSeq = int.Parse(dataTable.Rows[0]["PTC_SEQ"].ToString()) + 1;
                }

                var dt_threshhold = _model.loadThreshold(dataSeq, anlyClsCm, _view.anlySeq);
                string threshHold = dt_threshhold.Rows[0]["THRESHOLD"].ToString();
                _model.saveParticleInfo(dataSeq, fileSeq, anlyClsCm, pointSeq, material, newPoint, threshHold, _view.anlySeq);

                newPoint = $"{point.X}, {point.Y}";
                strParticleInfo particleInfo = new strParticleInfo(
                        dataSeq,
                        fileSeq,
                        anlyClsCm,
                        _view.ptcSeq,
                        material,
                        _view.tbCentX.Text,
                        _view.tbCentY.Text,
                        _view.tbSize.Text,
                        _view.tbArea.Text,
                        _view.tbLength.Text,
                        _view.tbWidth.Text,
                        threshHold,
                        threshHold,
                        threshHold,
                        newPoint,
                        pointSeq.ToString(),
                        shape,
                        _view.anlySeq
                        );


                _model.saveParticleResultInfo(particleInfo);
            }
        }
        #endregion
    }
}
