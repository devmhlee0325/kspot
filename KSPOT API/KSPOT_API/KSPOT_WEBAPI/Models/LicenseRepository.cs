using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

using System.Web.Configuration;
using Dapper;
using Npgsql;
using KSPOT_WEBAPI.Models;

namespace KSPOT_WEBAPI
{
    public class LicenseRepository
    {
        private string connectionString;

        public LicenseRepository()
        {
            connectionString = WebConfigurationManager.ConnectionStrings["PostgresConnection"].ConnectionString;
        }

        public IEnumerable<ReadModel> GetAll()
        {
            using (IDbConnection db = new NpgsqlConnection(connectionString))
            {
                return db.Query<ReadModel>("SELECT * FROM License WHERE del_yn='N'").ToList();
            }
        }

        public ReadModel GetByLicenseKey(string key)
        {
            using (IDbConnection db = new NpgsqlConnection(connectionString))
            {
                return db.Query<ReadModel>("SELECT * FROM License WHERE lic_key = @Id AND del_yn='N'", new { Id = key }).FirstOrDefault();
            }
        }

        public void SetPCKey(UpdateModel licenseModel)
        {
            if (licenseModel == null)
            {
                throw new ArgumentNullException(nameof(licenseModel));
            }

            using (IDbConnection db = new NpgsqlConnection(connectionString))
            {
                //var sqlQuery = " UPDATE License"
                //             + " SET pc_key = @pc_key,"
                //             + "     last_updt_dt = @update_dt"
                //             + " WHERE lic_key = @lic_key AND del_yn='N'";
                var sqlQuery = " UPDATE License"
                             + " SET pc_key = @pc_key,"
                             + "     last_updt_dt = (CASE WHEN @update_dt > COALESCE(last_updt_dt, '1900-01-01') THEN @update_dt ELSE last_updt_dt END)"
                             + " WHERE lic_key = @lic_key AND del_yn='N'";
                var parameters = new {
                    lic_key = licenseModel.lic_key,
                    pc_key = licenseModel.pc_key,
                    update_dt = DateTime.Now
                };

                int rowsAffected = db.Execute(sqlQuery, parameters);

                if (rowsAffected == 0)
                {
                    throw new Exception("No record updated. The provided license key may not exist.");
                }
            }
        }
    }
}