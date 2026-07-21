using WavePoApiSln.Data;
using WavePoApiSln.Models;
using WavePoApiSln.Models.OTPSection;
using WavePoApiSln.RequestModels;
using WavePoApiSln.Services;

namespace WavePoApiSln.Interfaces
{
    public interface IAuthService
    {
        Task<APILoginResponse> Login(LoginRequest loginRequest);

        // 🔄 Refresh Access Token
        Task<APIResponse> RefreshToken(string refreshToken);

        // 🚪 Logout (Revoke Refresh Token)
        Task Logout(string refreshToken);



        Task<UserModel> GetUserBasedOnLogin(string userName);
        Task<APIResponse> OtpSend(otp_request req);
        Task<APILoginResponse> OtpBasedLogin(varify_otp_request req);


        // for wave 
        Task<APIResponse> CallWaveVendorByCodeWave(string vendorCode, string apitype);
        Task<APIResponse> CallWaveAdminByCodeWave(string vendorCode, string apitype);
        Task<APIResponse> OtpSendWave(otp_request_wave req);
        Task<APIResponse> OtpBasedLoginWave(varify_otp_request_wave req);

        // for test sms

        Task<APIResponse> TestSMS(string mobile_no);
    }
}
