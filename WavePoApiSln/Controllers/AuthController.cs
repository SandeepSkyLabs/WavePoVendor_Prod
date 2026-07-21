using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WavePoApiSln.Interfaces;
using WavePoApiSln.Models;
using WavePoApiSln.Models.OTPSection;
using WavePoApiSln.Models.User;
using WavePoApiSln.RequestModels;
using WavePoApiSln.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WavePoApiSln.Controllers 
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        protected APIResponse _response;
        protected APILoginResponse _loginResponse;
        private readonly IConfiguration _configuration;
        public AuthController(IAuthService authService, IConfiguration configuration    )
        {
            _authService = authService;
            _response = new();
            _loginResponse = new();
            _configuration = configuration;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<APILoginResponse> Login([FromBody] LoginRequest loginRequest)
        {
            _loginResponse = await _authService.Login(loginRequest);
            return _loginResponse;

        }

        [HttpPost]
        [Route("RefreshToken")]
        public async Task<APIResponse> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return new APIResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    ActionResponse = "Refresh token is required"
                };
            }

            return await _authService.RefreshToken(request.RefreshToken);
        }


        [HttpPost]
        [Route("Logout")]
        public async Task Logout([FromBody] RefreshTokenRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.RefreshToken))
                return;

            await _authService.Logout(request.RefreshToken);
        }


        [HttpGet]
        [Route("GetUserBasedOnLogin")]
        [Authorize]
        public async Task<UserModel> GetUser(string userName)
        {
            var usr = await _authService.GetUserBasedOnLogin(userName);
            return usr;
        }

        [HttpPost]
        [Route("OtpSend")]
        public async Task<APIResponse> OtpSend([FromBody] otp_request loginRequest)
        {
            _response = await _authService.OtpSend(loginRequest);
            return _response;
        }


        [HttpPost]
        [Route("OtpBasedLogin")]
        public async Task<APILoginResponse> OtpBasedLogin([FromBody] varify_otp_request loginRequest)
        {
            _loginResponse = await _authService.OtpBasedLogin(loginRequest);
            return _loginResponse;
        }

        [HttpPost]
        [Route("CallWaveVendorByCodeWave/{vendorCode}/{apitype?}")]
        public async Task<APIResponse> CallWaveVendorByCodeWave(string vendorCode, string? apitype = "P")
        {
            apitype = string.IsNullOrWhiteSpace(apitype) ? "D" : apitype;

            apitype = _configuration["WaveApi:UrlType"];

            _response = await _authService.CallWaveVendorByCodeWave(vendorCode, apitype);
            return _response;
        }

        [HttpPost]
        [Route("CallWaveAdminByCodeWave/{vendorCode}/{apitype?}")]
        public async Task<APIResponse> CallWaveAdminByCodeWave(string vendorCode, string? apitype = "P")
        {
            apitype = string.IsNullOrWhiteSpace(apitype) ? "D" : apitype;
            apitype = _configuration["WaveApi:UrlType"];

            _response = await _authService.CallWaveAdminByCodeWave(vendorCode, apitype);
            return _response;
        }

        [HttpPost]
        [Route("OtpSendWave")]
        public async Task<APIResponse> OtpSendWave([FromBody] otp_request_wave loginRequest)
        {

            _response = await _authService.OtpSendWave(loginRequest);
            return _response;
        }

        [HttpPost]
        [Route("OtpBasedLoginWave")]
        public async Task<APIResponse> OtpBasedLoginWave([FromBody] varify_otp_request_wave loginRequest)
        {
            _response = await _authService.OtpBasedLoginWave(loginRequest);
            return _response;
        }

        [HttpGet]
        [Route("TestSMS/{mobile_no}")]
        public async Task<APIResponse> TestSMS(string mobile_no)
        {

            _response = await _authService.TestSMS(mobile_no);
            return _response;
        }




    }
}
