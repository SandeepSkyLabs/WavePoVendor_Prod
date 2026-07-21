using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WavePoApiSln.HelperClasses;
using WavePoApiSln.Interfaces;
using WavePoApiSln.Services;
using WavePoApiSln.wave_model;

namespace WavePoApiSln.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WavePOController : ControllerBase
    {
        private readonly IWaveService _backendService;
        protected APIResponse _response;

        public WavePOController(IWaveService backendService)
        {
            _backendService = backendService;
            _response = new();

        }

        [HttpPost]
        [Route("GetVendorPoHistoryAsync")]
        public async Task<ActionResult<APIResponse>> GetVendorPoHistoryAsync(PORequest dto)
        {
            try
            {

                _response = await _backendService.GetVendorPoHistoryAsync(dto);
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                     = new List<string>() { ex.ToString() };
            }
            return _response;
        }

        [HttpPost]
        [Route("GetPurchasingDocumentPerSupplierAsync")]
        public async Task<ActionResult<APIResponse>> GetPurchasingDocumentPerSupplierAsync(PODocSupRequest poDocReq)
        {
            try
            {

                _response = await _backendService.GetPurchasingDocumentPerSupplierAsync(poDocReq);
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                     = new List<string>() { ex.ToString() };
            }
            return _response;
        }

        [HttpPost]
        [Route("GetVendorLedgerAsync")]
        public async Task<ActionResult<APIResponse>> GetVendorLedgerAsync(VendorLedgerRequest poDocReq)
        {
            try
            {

                _response = await _backendService.GetVendorLedgerAsync(poDocReq);
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                     = new List<string>() { ex.ToString() };
            }
            return _response;
        }

        [HttpPost]
        [Route("ContractorBillSubmission")]
        public async Task<ActionResult<APIResponse>> ContractorBillSubmission(ContractorBillRequest dto)
        {
            try
            {

                _response = await _backendService.ContractorBillSubmission(dto);
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                     = new List<string>() { ex.ToString() };
            }
            return _response;
        }


        [HttpPost]
        [Route("GetVendorAuthenticationSearchAsync")]
        public async Task<ActionResult<APIResponse>> GetVendorAuthenticationSearchAsync(VendorSearchReq dto)
        {
            try
            {

                _response = await _backendService.GetVendorAuthenticationSearchAsync(dto);
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                     = new List<string>() { ex.ToString() };
            }
            return _response;
        }


    }
}
