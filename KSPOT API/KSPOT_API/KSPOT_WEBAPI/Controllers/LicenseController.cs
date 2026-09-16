using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Web.Http;
using System.Web.Http.Cors;
using KSPOT_WEBAPI.Models;

namespace KSPOT_WEBAPI.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class LicenseController : ApiController
    {
        private LicenseRepository repository;

        public LicenseController()
        {
            repository = new LicenseRepository();
        }

        // GET: api/PcInfo
        [HttpGet]
        public IEnumerable<ReadModel> Get()
        {
            return repository.GetAll();
        }

        // GET: api/PcInfo/5
        [HttpGet]
        public IHttpActionResult Get(string id)
        {
            var license = repository.GetByLicenseKey(id);
            if (license == null)
            {
                return NotFound();  // 404 Not Found
            }
            return Ok(license);  // 200 OK with data
        }

        // PUT: api/PcInfo/5
        [HttpPut]
        public IHttpActionResult Put(string id, [FromBody] UpdateModel licenseModel)
        {
            if (licenseModel == null)
            {
                return BadRequest("Invalid data. LicenseModel cannot be null.");
            }

            if (licenseModel.lic_key != id)
            {
                return BadRequest("License key in URL does not match the key in the request body.");
            }

            try
            {
                repository.SetPCKey(licenseModel);
                return Ok();  // 200 OK
            }
            catch (Exception ex)
            {
                // Log exception (ex) here if necessary
                return InternalServerError(ex);  // 500 Internal Server Error
            }
        }
        //public void Put(string licKey, string pcKey)
        //{
        //    repository.SetPCKey(licKey, pcKey);
        //}
    }
}