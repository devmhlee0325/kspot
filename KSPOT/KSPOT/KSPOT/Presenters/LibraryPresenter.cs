using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using KSPOT.Helpers;

namespace KSPOT.Presenters
{
    class LibraryPresenter
    {
        private readonly ILibraryView _view;
        LibraryManageView subView;

        public LibraryPresenter(ILibraryView view)
        {
            _view = view;

            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Open library");
                Setup();
                WireViewEvents();
            }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.LibraryManager.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
        }

        private void InstanceSetting()
        {
            subView = new LibraryManageView();
            _view.mainPanel.Controls.Add(subView);
            subView.Dock = System.Windows.Forms.DockStyle.Fill;
            subView.Show();
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            // LibraryPresenter Event
            _view.LoadView += _view_LoadView;
            _view.CloseForm += view_CloseForm;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {

        }

        private void view_CloseForm(object sender, EventArgs e)
        {
            
        }
        #endregion
    }
}
