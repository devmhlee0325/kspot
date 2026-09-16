using KSPOT.Helpers;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Presenters
{
    class MainPresenter
    {
        private readonly IMainView _view;
        PythonDotNet instance;

        //VisualizationView subView;
        MainPanelView subView;

        public MainPresenter(IMainView view)
        {
            _view = view;

            //Helpers.UI.BarManager.initializeMenuBar(_view.barManager);
            //Helpers.UI.BarManager.enableButtonMenu(ProgramStep.Initialize);
            Helpers.UI.TopMenuManager.initializeTopMenu(_view.barManager);
            Helpers.UI.TopMenuManager.enableButtonMenu(ProgramStep.Initialize);

            DevExpress.XtraBars.BarButtonItem[] items = new DevExpress.XtraBars.BarButtonItem[] { };
            int count = _view.ribbonControl.Items.Count;

            Helpers.UI.RibbonManager.initializeRibbon(_view.ribbonControl);
            Helpers.UI.RibbonManager.enableButtonMenu(ProgramStep.Initialize);

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
        }

        private void InstanceSetting()
        {
            instance = PythonDotNet.Instance;

            //Helpers.UI.BarManager.initTitleBar(_view.barBottom);
            Helpers.UI.BarStatusManager.initStatusLabel(_view.barBottom);

            //subView = new VisualizationView();
            //_view.mainPanel.Controls.Add(subView);
            //subView.Dock = DockStyle.Fill;
            //subView.Show();

            subView = new MainPanelView();
            _view.mainPanel.Controls.Add(subView);
            subView.Dock = DockStyle.Fill;
            subView.Show();
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            // MainPresenter Event
            _view.LoadView += _view_LoadView;
            _view.CloseForm += view_CloseForm;

            _view.RibbonButtonHomeEvent += _view_RibbonButtonHomeEvent;
            _view.RibbonButtonGoBackEvent += _view_RibbonButtonGoBackEvent;
            _view.RibbonButtonGoForwardEvent += _view_RibbonButtonGoForwardEvent;
            _view.RibbonButtonProjectAddEvent += _view_RibbonButtonProjectAddEvent;
            _view.RibbonButtonOpenFileEvent += _view_RibbonButtonOpenFileEvent;
            _view.RibbonButtonRunAIEvent += _view_RibbonButtonRunAIEvent;
            _view.RibbonButtonRunLSEvent += _view_RibbonButtonRunLSEvent;
            _view.RibbonButtonReportEvent += _view_RibbonButtonReportEvent;
            _view.RibbonButtonPrintEvent += _view_RibbonButtonPrintEvent;
            _view.RibbonButtonPreferenceEvent += _view_RibbonButtonPreferenceEvent;

            _view.RibbonButtonRunAI20Event += _view_RibbonButtonRunAI20Event;
            _view.RibbonButtonBatchAIEvent += _view_RibbonButtonBatchAIEvent;
            _view.RibbonButtonBatchLSEvent += _view_RibbonButtonBatchLSEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            
        }
        private void view_CloseForm(object sender, EventArgs e)
        {
            Configuration.CloseForm();
        }

        private void _view_RibbonButtonHomeEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonHomeButtonClick(sender, e);
        }
        private void _view_RibbonButtonGoBackEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonGoBackButtonClick(sender, e);
        }
        private void _view_RibbonButtonGoForwardEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonGoForwardButtonClick(sender, e);
        }

        private void _view_RibbonButtonProjectAddEvent(object sender, EventArgs e)
        {
            var view = new ThemeInfoView(null);
            view.ShowDialog();

            Helpers.UI.RibbonManager.ProjectListRefresh(sender, e);
        }
        private void _view_RibbonButtonOpenFileEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonOpenFileButtonClick(sender, e);
        }
        private void _view_RibbonButtonRunAIEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonRunAIButtonClick(sender, e);
        }
        private void _view_RibbonButtonRunAI20Event(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonRunAI20ButtonClick(sender, e);
        }
        private void _view_RibbonButtonRunAIOODEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonRunAIOODButtonClick(sender, e);
        }
        private void _view_RibbonButtonRunLSEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonRunLSButtonClick(sender, e);
        }
        private void _view_RibbonButtonReportEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonReportButtonClick(sender, e);
        }
        private void _view_RibbonButtonPrintEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonPrintButtonClick(sender, e);
        }
        private void _view_RibbonButtonPreferenceEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonPreferenceButtonClick(sender, e);
        }
        private void _view_RibbonButtonBatchAIEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonBatchAIButtonClick(sender, e);
        }
        private void _view_RibbonButtonBatchLSEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.RibbonBatchLSButtonClick(sender, e);
        }

        #endregion
    }
}
