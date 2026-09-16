using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Presenters
{
    class SpectrumFileEditPresenter
    {
        private readonly ISpectrumFileEditView _view;
        private SpectrumFileEditModel _model;
        LogSingleton logger;
        private int _logNumber = LogNumber.LibraryManager.ToInteger();

        public SpectrumFileEditPresenter(ISpectrumFileEditView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        private void Setup()
        {
            logger = LogSingleton.Instance;
            _model = new SpectrumFileEditModel();

            SpectrumFileInfoSet();
        }

        private void SpectrumFileInfoSet()
        {
            var rslt = _model.LoadMaterialCode(_view.sptSeq);
            if (rslt != null)
            {
                _view.tbFileName.Text = rslt[0];

                _view.matetrialCode = rslt[1];
                _view.tbMaterialCode.Text = rslt[1];
            }
            else
            {
                logger.Log(LogLevel.Error, _logNumber, "Spectrum file info load fail");
            }
        }

        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.btnEditClick += _view_btnEditClick;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            loadSpectrumCoordinate();
        }

        private void _view_btnEditClick(object sender, EventArgs e)
        {
            SpectrumInfoEdit();
        }

        private void loadSpectrumCoordinate()
        {
            DataTable dt_coordinate = _model.LoadSpectrumCoordinate(_view.sptSeq);
            _view.spectrumCoordinateGridControl.DataSource = dt_coordinate;

            // gridview design
            Helpers.UI.GridManager.editGridDesign(_view.spectrumCoordinateGridControl);
            //_view.projectListGridView.OptionsBehavior.Editable = false;
        }

        private void SpectrumInfoEdit()
        {
            string seq = _view.sptSeq;
            string fileName = _view.tbFileName.Text;
            DataTable table = _view.spectrumCoordinateGridControl.DataSource as DataTable;
            //library_spectrum
            _model.EditLibrarySpectrum(fileName, seq);

            //library_spectrum_data
            _model.DeleteLibrarySpectrumData(seq);
            _model.EditLibrarySpectrumData(table, seq);
        }
    }
}
