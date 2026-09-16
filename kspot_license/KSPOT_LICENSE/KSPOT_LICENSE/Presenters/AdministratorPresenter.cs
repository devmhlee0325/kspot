using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Presenters
{
    class AdministratorPresenter
    {
        private readonly IAdministratorView _view;

        public AdministratorPresenter(IAdministratorView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            if (GlobalVariable.isOffline == true)
                return;

            GridDataSet();
            GridDesignSet();
        }

        private void GridDataSet()
        {
            // 발급자 리스트
            DataTable dt = LicenseModel.loadSystemUserList(SystemUserType.Issuer);
            _view.issuerGridView.Columns.Clear();
            _view.issuerGridControl.DataSource = dt;

            // 판매자 리스트
            dt = LicenseModel.loadSystemUserList(SystemUserType.Seller);
            _view.sellerGridView.Columns.Clear();
            _view.sellerGridControl.DataSource = dt;
        }
        private void GridDesignSet()
        {
            // Grid Design 반영
            Helpers.GridViewHelper.gridCheckRowDesign(_view.issuerGridView, false);
            _view.issuerGridView.Columns[0].Caption = "고객 아이디";
            _view.issuerGridView.Columns[1].Caption = "고객명";
            _view.issuerGridView.Columns[2].Caption = "소속명";
            _view.issuerGridView.Columns[3].Caption = "이메일";
            _view.issuerGridView.Columns[4].Caption = "주소";

            _view.issuerGridView.Columns[0].Width = 200;
            _view.issuerGridView.Columns[1].Width = 100;
            _view.issuerGridView.Columns[2].Width = 100;
            _view.issuerGridView.Columns[3].Width = 150;
            _view.issuerGridView.Columns[4].Width = 200;

            // Grid Design 반영
            Helpers.GridViewHelper.gridCheckRowDesign(_view.sellerGridView, false);
            _view.sellerGridView.Columns[0].Caption = "고객 아이디";
            _view.sellerGridView.Columns[1].Caption = "고객명";
            _view.sellerGridView.Columns[2].Caption = "소속명";
            _view.sellerGridView.Columns[3].Caption = "이메일";
            _view.sellerGridView.Columns[4].Caption = "주소";

            _view.sellerGridView.Columns[0].Width = 200;
            _view.sellerGridView.Columns[1].Width = 100;
            _view.sellerGridView.Columns[2].Width = 100;
            _view.sellerGridView.Columns[3].Width = 150;
            _view.sellerGridView.Columns[4].Width = 200;
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.UpdateView += _view_UpdateView;
        }
        private void _view_LoadView(object sender, EventArgs e)
        {

        }

        private void _view_UpdateView(object sender, EventArgs e)
        {
            GridDataSet();
            GridDesignSet();
        }
        #endregion
    }
}
