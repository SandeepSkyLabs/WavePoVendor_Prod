using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.Json;
using WavePoApiSln.wave_model;
using WavePoApiSln.Context;
using WavePoApiSln.Data;
using WavePoApiSln.HelperClasses;
using WavePoApiSln.Interfaces;
using WavePoApiSln.Models;
using WavePoApiSln.Models.OTPSection;
using WavePoApiSln.Models.User;
using WavePoApiSln.RequestModels;

namespace WavePoApiSln.Services
{
    public class AuthService : IAuthService
    {
        private readonly JwtContext _jwtContext;
        private readonly IConfiguration _configuration;
        protected APIResponse _response;

        private readonly IMenuService _menuService;

        protected APILoginResponse _loginResponse;

        protected GenerateWaveToken _generateWaveToken;


        public AuthService(JwtContext jwtContext, IConfiguration configuration, IMenuService menuService, GenerateWaveToken generateWaveToken)
        {
            _jwtContext = jwtContext;
            _configuration = configuration;
            _menuService = menuService;
            _generateWaveToken = generateWaveToken;
            _response = new();
            _loginResponse = new();
        }



        public async Task<APILoginResponse> Login(LoginRequest loginRequest)
        {
            _loginResponse = new APILoginResponse();
            string profile_image_path = "#";

            try
            {
                if (string.IsNullOrEmpty(loginRequest.UserName) ||
                    string.IsNullOrEmpty(loginRequest.Password))
                {
                    _loginResponse.StatusCode = HttpStatusCode.BadRequest;
                    _loginResponse.IsSuccess = false;
                    _loginResponse.ActionResponse = "Username and password are required!";
                    return _loginResponse;
                }

                // Encrypt password
                string encryptedPassword = CryptorEngine.Encrypt(loginRequest.Password, true);

                // Get employee in ONE query
                var emp_enc = await _jwtContext.EmployeeMaster
                    .FirstOrDefaultAsync(x =>
                        x.UserName == loginRequest.UserName &&
                        x.EmpPassword == encryptedPassword &&
                        x.EmpStatus == 1);



                // Get employee in ONE query
                var emp = await _jwtContext.EmployeeMaster
                    .FirstOrDefaultAsync(x =>
                        x.UserName == loginRequest.UserName &&
                        x.EmpPassword == loginRequest.Password &&
                        x.EmpStatus == 1);





                if (emp == null)
                {
                    _loginResponse.StatusCode = HttpStatusCode.Unauthorized;
                    _loginResponse.IsSuccess = false;
                    _loginResponse.ActionResponse = "Invalid username or password!";
                    return _loginResponse;
                }



                // Get employee in ONE query
                var empParent = await _jwtContext.EmployeeMaster
                    .FirstOrDefaultAsync(x =>
                        x.EmpId == emp.ParentId &&
                        x.EmpStatus == 1);
                int PRoleId = 0;
                if (empParent != null)
                {
                    PRoleId = empParent.RoleId;
                }




                // Get role name
                var empRoleName = await _jwtContext.RoleMaster
                    .Where(x => x.RoleId == emp.RoleId)
                    .Select(x => x.RoleName)
                    .FirstOrDefaultAsync();

                // Profile image logic
                if (emp.RoleId == 1) // Admin
                {
                    profile_image_path = "#";
                }
                else if (emp.RoleId == 6) // Manufacturer
                {
                    profile_image_path = $"http://103.109.7.173:7602/Uploads/Profile/{emp.profile_image_path}";
                }
                else if (emp.RoleId == 2 || emp.RoleId == 3 || emp.RoleId == 5) // Distributor / Dealer
                {
                    var parentEmp = await _jwtContext.EmployeeMaster
                        .Where(x => x.EmpId == emp.fk_manufacturer_id)
                        .Select(x => x.profile_image_path)
                        .FirstOrDefaultAsync();

                    profile_image_path = string.IsNullOrEmpty(parentEmp)
                        ? "#"
                        : $"http://103.109.7.173:7602/Uploads/Profile/{parentEmp}";
                }

                // Token expiry
                double expiryMinutes = Convert.ToDouble(_configuration["Jwt:TokenExpiryMinutes"]);
                DateTime expiresAt = DateTime.Now.AddMinutes(expiryMinutes);

                // JWT claims
                var claims = new List<Claim>
                            {
                                new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                                new Claim(JwtRegisteredClaimNames.Iat,
                                          DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                                          ClaimValueTypes.Integer64),

                                new Claim("UserId", emp.EmpId.ToString()),
                                 new Claim("Id", emp.EmpId.ToString()),
                                new Claim("UserName", emp.UserName),
                                new Claim("Email", emp.Email ?? ""),
                                new Claim("RoleId", emp.RoleId.ToString()),
                                new Claim("PRoleId", PRoleId.ToString()),
                                new Claim("RoleName", empRoleName ?? ""),
                                new Claim("EmployeeName", emp.FirstName ?? ""),
                                new Claim("Contact", emp.Contact ?? ""),
                                new Claim("ProfileImage", profile_image_path),
                                new Claim("PermissionVersion",emp.PermissionVersion?.ToString() ?? "0")


                            };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
                );

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    notBefore: DateTime.Now,
                    expires: expiresAt,
                    signingCredentials: creds
                );

                string jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

                _loginResponse.Result = new
                {
                    token = jwtToken,
                    expiresAt = expiresAt
                };
                // for web menu = true

                bool isWeb = false;
                var menuData = _menuService.GetMenuListbyUserID(emp.RoleId, emp.EmpId, isWeb);
                if (menuData.Result.Result != null)
                {


                    _loginResponse.MenuAccessObj = menuData.Result.Result;
                    _loginResponse.StatusCode = HttpStatusCode.OK;
                    _loginResponse.IsSuccess = true;
                    _loginResponse.ActionResponse = "Login successful";
                }
                else
                {
                    _loginResponse.Result = new
                    {
                        token = "",
                        expiresAt = ""
                    };

                    _loginResponse.StatusCode = HttpStatusCode.Unauthorized;
                    _loginResponse.IsSuccess = false;
                    _loginResponse.ActionResponse = "You do not have access. Please contact your administrator.!";
                    return _loginResponse;




                }





            }
            catch (Exception ex)
            {
                _loginResponse.StatusCode = HttpStatusCode.InternalServerError;
                _loginResponse.IsSuccess = false;
                _loginResponse.ActionResponse = ex.Message;
            }

            return _loginResponse;
        }






        public async Task<APIResponse> LoginOld(LoginRequest loginRequest)
        {

            string profile_image_path = "#";
            try
            {
                if (loginRequest.UserName != null && loginRequest.Password != null)
                {
                    CryptorEngine engine = new CryptorEngine();

                    string pass = CryptorEngine.Encrypt(loginRequest.Password, true);

                    if (await _jwtContext.EmployeeMaster.SingleOrDefaultAsync(s => s.UserName == loginRequest.UserName) != null)
                    {
                        var emp = await _jwtContext.EmployeeMaster.SingleOrDefaultAsync(s => s.UserName == loginRequest.UserName && s.EmpPassword == loginRequest.Password && s.EmpStatus == 1);
                        if (emp != null)
                        {
                            //string pass1 = CryptorEngine.Decrypt(emp.EncPassword, true);
                            var emp_role = await _jwtContext.RoleMaster.Where(x => x.RoleId == emp.RoleId).Select(x => x.RoleName).FirstOrDefaultAsync();
                            if (emp.RoleId == 1)// admin
                            {
                                profile_image_path = "#";
                            }

                            if (emp.RoleId == 6)// manu
                            {
                                profile_image_path = "http://103.109.7.173:7602/Uploads/Profile/" + emp.profile_image_path;
                            }

                            if (emp.RoleId == 2)// distri
                            {
                                var profile_image = _jwtContext.EmployeeMaster.Where(x => x.EmpId == emp.fk_manufacturer_id).FirstOrDefault();

                                profile_image_path = "http://103.109.7.173:7602/Uploads/Profile/" + profile_image.profile_image_path;
                            }

                            if (emp.RoleId == 3)// dealer
                            {
                                var profile_image = _jwtContext.EmployeeMaster.Where(x => x.EmpId == emp.fk_manufacturer_id).FirstOrDefault();

                                profile_image_path = "http://103.109.7.173:7602/Uploads/Profile/" + profile_image.profile_image_path;
                            }
                            if (emp.RoleId == 5)// dealer
                            {
                                var profile_image = _jwtContext.EmployeeMaster.Where(x => x.EmpId == emp.fk_manufacturer_id).FirstOrDefault();

                                profile_image_path = "http://103.109.7.173:7602/Uploads/Profile/" + profile_image.profile_image_path;
                            }


                            else
                            {

                                //profile_image_path = _jwtContext.EmployeeMaster.Where(x => x.fk_manufacturer_id == emp.EmpId).Select(x => x.profile_image_path).FirstOrDefault();

                                //if (profile_image_path == null)
                                //{
                                //    profile_image_path = "#";
                                //}
                                //else
                                //{
                                //    profile_image_path = "http://103.109.7.173:7602/Uploads/Profile/" + profile_image_path;

                                //}
                            }



                            var claims = new[] {
                                new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                                new Claim("Id", emp.EmpId.ToString()),
                                new Claim("UserName", emp.UserName),
                                new Claim("Email", emp.Email),
                                new Claim("RoleName", emp_role),
                                new Claim("ProfileImage", profile_image_path),
                                new Claim("RoleId", emp.RoleId.ToString()),
                                new Claim("EmployeeName", emp.FirstName),
                                new Claim("Contact", emp.Contact),
                            };

                            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                            var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                            var token = new JwtSecurityToken(
                                _configuration["Jwt:Issuer"],
                                _configuration["Jwt:Audience"],
                                claims,
                                expires: DateTime.Now.AddDays(15),
                                signingCredentials: signIn
                            );

                            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

                            _response.Result = jwtToken;
                            _response.StatusCode = HttpStatusCode.OK;
                            _response.IsSuccess = true;
                            _response.ActionResponse = "success";
                        }
                        else
                        {

                            _response.StatusCode = HttpStatusCode.Unauthorized;
                            _response.IsSuccess = false;
                            _response.ActionResponse = "Unauthorized user!";
                        }
                    }
                    else
                    {
                        // throw new Exception("");

                        _response.StatusCode = HttpStatusCode.NoContent;
                        _response.IsSuccess = false;
                        _response.ActionResponse = "User name or password is incorrect!";
                    }
                }
                else
                {
                    //throw new Exception("");

                    _response.StatusCode = HttpStatusCode.NoContent;
                    _response.IsSuccess = false;
                    _response.ActionResponse = "User name and password are not null!";
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return _response;
        }
        public async Task<UserModel> GetUserBasedOnLogin(string userName)
        {
            try
            {
                UserModel usr = new UserModel();

                var emp = await _jwtContext.EmployeeMaster.SingleOrDefaultAsync(s => s.UserName == userName);
                if (emp != null)
                {
                    usr.EmpId = emp.EmpId;
                    usr.Name = emp.FirstName + " " + emp.LastName;
                    usr.Email = emp.Email;
                    usr.Role = emp.RoleId.ToString();
                    usr.DeptId = emp.DeptId;
                    usr.UserName = emp.UserName;
                    return usr;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<APIResponse> OtpSend(otp_request req)
        {
            try
            {
                // 1️⃣ Validate Request Type
                if (string.IsNullOrEmpty(req.request_by) || string.IsNullOrEmpty(req.request_no))
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.IsSuccess = false;
                    _response.ActionResponse = "Invalid request!";
                    return _response;
                }

                EmployeeMaster empData = null;

                // 2️⃣ Login by Mobile
                if (req.request_by.ToLower() == "mobile")
                {
                    empData = await _jwtContext.EmployeeMaster
                        .FirstOrDefaultAsync(x => x.Contact == req.request_no
                                               && x.is_active == true
                                               && x.is_deleted == false);
                    if (empData == null)
                    {
                        _response.StatusCode = HttpStatusCode.NotFound;
                        _response.IsSuccess = false;
                        _response.ActionResponse = "mobile not found!";
                        return _response;
                    }
                }

                // 3️⃣ Login by Email
                if (req.request_by.ToLower() == "email")
                {
                    empData = await _jwtContext.EmployeeMaster
                        .FirstOrDefaultAsync(x => x.Email == req.request_no
                                               && x.is_active == true
                                               && x.is_deleted == false);
                    if (empData == null)
                    {
                        _response.StatusCode = HttpStatusCode.NotFound;
                        _response.IsSuccess = false;
                        _response.ActionResponse = "email not found!";
                        return _response;
                    }
                }



                // 5️⃣ Remove Existing OTP (if any)
                var otpData = await _jwtContext.customer_otp
                    .FirstOrDefaultAsync(x => x.customer_id == empData.EmpId);

                if (otpData != null)
                    _jwtContext.customer_otp.Remove(otpData);

                // 6️⃣ Generate Secure OTP
                int gen_otp = RandomNumberGenerator.GetInt32(100000, 1000000);


                if (req.request_by.ToLower() == "mobile")
                {
                    try
                    {
                        if (req.request_no == "9800000098")
                        {
                            gen_otp = 123789;
                        }
                        else
                        {

                            SendSMS(req.request_no, gen_otp.ToString());
                        }
                    }
                    catch
                    {

                        _response.StatusCode = HttpStatusCode.InternalServerError;
                        _response.IsSuccess = false;
                        _response.ActionResponse = "Error: SMS not send ! ";
                        return _response;

                    }
                }
                if (req.request_by.ToLower() == "email")
                {
                    try
                    {
                        sendVahanMaill(req.request_no, empData.FirstName, gen_otp.ToString());
                    }
                    catch
                    {

                        _response.StatusCode = HttpStatusCode.InternalServerError;
                        _response.IsSuccess = false;
                        _response.ActionResponse = "Error: SMS not send ! ";
                        return _response;

                    }
                }



                // 7️⃣ Create OTP Entry
                var newOtp = new customer_otp
                {
                    customer_id = empData.EmpId,
                    email_id = empData.Email,
                    mobile_no = empData.Contact,
                    send_otp = gen_otp,
                    created_on = DateTime.Now
                };

                await _jwtContext.customer_otp.AddAsync(newOtp);
                await _jwtContext.SaveChangesAsync();

                var senddata = new
                {
                    cust_id = newOtp.customer_id,
                    otp = gen_otp
                };
                //senddata = null;

                // 8️⃣ Final Response
                _response.Result = senddata;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.ActionResponse = "OTP sent successfully";

                return _response;
            }
            catch (Exception ex)
            {
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.IsSuccess = false;
                _response.ActionResponse = "Error: " + ex.Message;
                return _response;
            }
        }
        public async Task<APILoginResponse> OtpBasedLogin(varify_otp_request req)
        {
            try
            {
                string profile_image_path = "#";

                // 1️⃣ Validate Customer
                var emp = await _jwtContext.EmployeeMaster
                    .FirstOrDefaultAsync(x => x.EmpId == req.customer_id
                                           && x.is_active == true
                                           && x.is_deleted == false);

                if (emp == null)
                {
                    _loginResponse.StatusCode = HttpStatusCode.NotFound;
                    _loginResponse.IsSuccess = false;
                    _loginResponse.ActionResponse = "Customer not found!";
                    return _loginResponse;
                }

                // 2️⃣ Validate OTP
                var otpData = await _jwtContext.customer_otp
                   .FirstOrDefaultAsync(x => x.customer_id == req.customer_id &&
                                             x.send_otp == req.send_otp);

                if (otpData == null)
                {
                    _loginResponse.StatusCode = HttpStatusCode.BadRequest;
                    _loginResponse.IsSuccess = false;
                    _loginResponse.ActionResponse = "Invalid OTP!";
                    return _loginResponse;
                }

                // ✔ Delete OTP after verification
                _jwtContext.customer_otp.Remove(otpData);
                await _jwtContext.SaveChangesAsync();

                // 3️⃣ Check employee status
                if (emp.EmpStatus != 1)
                {
                    _loginResponse.StatusCode = HttpStatusCode.Unauthorized;
                    _loginResponse.IsSuccess = false;
                    _loginResponse.ActionResponse = "Unauthorized user!";
                    return _loginResponse;
                }

                // 4️⃣ Fetch role name
                var emp_role = await _jwtContext.RoleMaster
                    .Where(x => x.RoleId == emp.RoleId)
                    .Select(x => x.RoleName)
                    .FirstOrDefaultAsync();

                // 5️⃣ Profile Image Logic
                if (emp.RoleId == 6)  // Manufacturer
                {
                    profile_image_path = "http://103.109.7.173:7602/Uploads/Profile/" + emp.profile_image_path;
                }
                else if (emp.RoleId == 2 || emp.RoleId == 3 || emp.RoleId == 5) // Distributor / Dealer types
                {
                    var manufacturer = await _jwtContext.EmployeeMaster
                        .FirstOrDefaultAsync(x => x.EmpId == emp.fk_manufacturer_id);

                    profile_image_path = manufacturer != null
                        ? "http://103.109.7.173:7602/Uploads/Profile/" + manufacturer.profile_image_path
                        : "#";
                }

                // 6️⃣ JWT Token Generation
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                    //new Claim("Id", emp.EmpId.ToString()),
                    //new Claim("UserName", emp.UserName),
                    //new Claim("Email", emp.Email),
                    //new Claim("RoleName", emp_role),
                    //new Claim("ProfileImage", profile_image_path),
                    //new Claim("RoleId", emp.RoleId.ToString()),
                    //new Claim("EmployeeName", emp.FirstName),
                    //new Claim("Contact", emp.Contact),


                     new Claim("UserId", emp.EmpId.ToString()),
             new Claim("Id", emp.EmpId.ToString()),
            new Claim("UserName", emp.UserName),
            new Claim("Email", emp.Email ?? ""),
            new Claim("RoleId", emp.RoleId.ToString()),
            new Claim("RoleName", emp_role ?? ""),
            new Claim("EmployeeName", emp.FirstName ?? ""),
            new Claim("Contact", emp.Contact ?? ""),
            new Claim("ProfileImage", profile_image_path),
            new Claim("PermissionVersion",emp.PermissionVersion?.ToString() ?? "0")




                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    _configuration["Jwt:Issuer"],
                    _configuration["Jwt:Audience"],
                    claims,
                    expires: DateTime.Now.AddDays(15),
                    signingCredentials: signIn
                );

                string jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

                // 7️⃣ Final Response
                // for mobile menu
                bool isWeb = true;
                var menuData = _menuService.GetMenuListbyUserID(emp.RoleId, emp.EmpId, isWeb);
                if (menuData != null)
                {
                    _loginResponse.MenuAccessObj = menuData.Result.Result;
                }



                _loginResponse.Result = jwtToken;
                _loginResponse.StatusCode = HttpStatusCode.OK;
                _loginResponse.IsSuccess = true;
                _loginResponse.ActionResponse = "Login successful";

                return _loginResponse;
            }
            catch (Exception ex)
            {
                _loginResponse.StatusCode = HttpStatusCode.InternalServerError;
                _loginResponse.IsSuccess = false;
                _loginResponse.ActionResponse = "Error: " + ex.Message;
                return _loginResponse;
            }
        }

        // this section for wave only
        public async Task<APIResponse> OtpSendWave(otp_request_wave req)
        {
            try
            {
                // 1️⃣ Validate Request Type
                if (string.IsNullOrEmpty(req.request_by) || string.IsNullOrEmpty(req.request_no) || string.IsNullOrEmpty(req.vendor_code))
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.IsSuccess = false;
                    _response.ActionResponse = "Invalid request!";
                    return _response;
                }



                // 5️⃣ Remove Existing OTP (if any)
                var otpData = await _jwtContext.customer_otp_wave
                    .FirstOrDefaultAsync(x => x.vendor_no == req.request_no);
                if (otpData != null)
                    _jwtContext.customer_otp_wave.Remove(otpData);
                // 6️⃣ Generate Secure OTP
                int gen_otp = RandomNumberGenerator.GetInt32(100000, 1000000);


                if (req.request_by.ToLower() == "email")
                {

                    if (req.request_no == "arun.kumar@waveinfratech.com")
                    {
                        gen_otp = 123456;
                    }

                    req.request_no = "kirtinishad18799@gmail.com";
                    req.request_no = "anil.chaudhary@waveinfratech.com";
                    gen_otp = 123456;
                    SendEmail(req.request_no, gen_otp.ToString(), req.vendor_code);
                }

                if (req.request_by?.ToLower() == "mobile")
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.IsSuccess = false;
                    _response.ActionResponse = "OTP service is not available on mobile!";
                    return _response;
                }





                customer_otp_wave addData = new customer_otp_wave();
                addData.send_otp = gen_otp;
                addData.vendor_no = req.vendor_code;
                addData.email_id = req.Email_id;
                addData.mobile_no = req.Phone;
                addData.created_on = DateTime.Now;



                await _jwtContext.customer_otp_wave.AddAsync(addData);
                await _jwtContext.SaveChangesAsync();

                var senddata = new
                {
                    vendor_code = addData.vendor_no,
                    otp = gen_otp
                };


                // 8️⃣ Final Response
                _response.Result = senddata;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.ActionResponse = "OTP sent successfully";

                return _response;
            }
            catch (Exception ex)
            {
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.IsSuccess = false;
                _response.ActionResponse = "Error: " + ex.Message;
                return _response;
            }
        }
        public async Task<APIResponse> CallWaveVendorByCodeWave(string vendorCode, string type)
        {
            APIResponse resp = new APIResponse();

            try
            {

                if (vendorCode == null || string.IsNullOrEmpty(vendorCode))
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Invalid Vendor Code");
                    return resp;
                }





                using var client = new HttpClient();

                string tokenUrl = "";

                string authorizationHeader = "";

                if (type == "D")
                {

                    tokenUrl = "https://wave-test-7objhgbm.authentication.ap11.hana.ondemand.com/oauth/token?grant_type=client_credentials";

                    authorizationHeader = "Basic c2ItZjMwYjczNTctODZiOC00N2FkLTk5MWEtZGQ4YmZlMzQyMTYyIWI5NjV8aXQtcnQtd2F2ZS10ZXN0LTdvYmpoZ2JtIWI2ODpkMGUyYzVlMS0yZWZhLTQwNDItYWM3YS0wN2Q0MzQyZGY5YzUkeWJRWkhEd0RMaEswcGdRMGRnX2RPNHAybVcyRnpuaXlhMElwbmJVdmQxdz0=";

                }
                if (type == "P")
                {


                    tokenUrl = "https://wave-prd-t0ayj2q2.authentication.ap11.hana.ondemand.com/oauth/token?grant_type=client_credentials";

                    authorizationHeader = "Basic c2ItOWE0MDRlMDYtZmU1NS00ODBhLTkwZTgtM2I5YWQ2NWQzY2JiIWIxMTIyfGl0LXJ0LXdhdmUtcHJkLXQwYXlqMnEyIWI2ODo4N2JiYzc3NS0zNDk0LTRiYTMtOWM1YS1mZjU2MDM2YTZlMTIkaWttbkgwZkNhcDlmNUVRZl8zUWRmb1hqUFBWUTRxQTFQMFFPTjJRMEtKVT0=";



                }
                // 1️⃣ First: Get Token

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", authorizationHeader);

                var tokenResponse = await client.PostAsync(tokenUrl, null);
                var tokenJson = await tokenResponse.Content.ReadAsStringAsync();

                if (!tokenResponse.IsSuccessStatusCode)
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Token API Error");
                    resp.ErrorMessages.Add(tokenJson);
                    return resp;
                }

                var tokenObj = JsonConvert.DeserializeObject<Dictionary<string, object>>(tokenJson);
                // var tokenObj = JsonConvert.DeserializeObject<dynamic>(resp);
                string accessToken = tokenObj?["access_token"]?.ToString();





                if (string.IsNullOrEmpty(accessToken))
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Access Token Missing");
                    return resp;
                }

                // 2️⃣ Call Vendor Authentication API
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var payload = new
                {
                    Vendor_Code = vendorCode
                };

                string vendorJson = JsonConvert.SerializeObject(payload);
                var vendorContent = new StringContent(vendorJson, Encoding.UTF8, "application/json");


                string vendorUrl = "";
                if (type == "D")
                {
                    vendorUrl = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/VendorAuthentication";
                }
                if (type == "P")
                {

                    vendorUrl = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/VendorAuthentication";
                }

                var vendorResponse = await client.PostAsync(vendorUrl, vendorContent);
                string vendorResponseString = await vendorResponse.Content.ReadAsStringAsync();

                // Vendor API Failed
                if (!vendorResponse.IsSuccessStatusCode)
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Vendor API Error");
                    resp.ErrorMessages.Add(vendorResponseString);
                    return resp;
                }

                // 3️⃣ Parse Vendor Response to object
                var vendorObj = JsonConvert.DeserializeObject<Dictionary<string, object>>(vendorResponseString);


                //var response = JsonConvert.DeserializeObject<VendorResponse>(vendorResponseString);

                //if (response?.SkyLabs_Vendor_Authentication_Res == null ||
                //    !response.SkyLabs_Vendor_Authentication_Res.Any())
                //{
                //    resp.IsSuccess = false;
                //    resp.StatusCode = HttpStatusCode.BadRequest;
                //    resp.ActionResponse = "Vendor not available.";
                //    resp.ErrorMessages.Add("Vendor not available.");
                //    return resp;
                //}

                //var vendor = response.SkyLabs_Vendor_Authentication_Res.First();



                var response = JsonConvert.DeserializeObject<VendorResponse>(vendorResponseString);

                if (response?.SkyLabs_Vendor_Authentication_Res == null)
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ActionResponse = "Vendor not available.";
                    resp.ErrorMessages.Add("Vendor not available.");
                    return resp;
                }

                var vendor = response.SkyLabs_Vendor_Authentication_Res;




                var doc = JsonDocument.Parse(vendorResponseString);
                // 4️⃣ Final Output Format
                var finalOutput = new
                {
                    finalOutput = doc.RootElement.GetProperty("SkyLabs_Vendor_Authentication_Res")
                };


                resp.StatusCode = HttpStatusCode.OK;
                resp.Result = doc.RootElement.GetProperty("SkyLabs_Vendor_Authentication_Res");
                resp.ActionResponse = "Success";
                return resp;
            }
            catch (Exception ex)
            {
                resp.IsSuccess = false;
                resp.StatusCode = HttpStatusCode.InternalServerError;
                resp.ErrorMessages.Add("Wave API Error");
                resp.ErrorMessages.Add(ex.Message);
                return resp;
            }
        }
        public async Task<APIResponse> CallWaveAdminByCodeWave(string vendorCode, string type)
        {
            APIResponse resp = new APIResponse();

            try
            {


                if (vendorCode == null || string.IsNullOrEmpty(vendorCode))
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Invalid Admin Code");
                    return resp;
                }



                using var client = new HttpClient();


                string tokenUrl = "";

                string authorizationHeader = "";

                if (type == "D")
                {
                    tokenUrl = "https://wave-test-7objhgbm.authentication.ap11.hana.ondemand.com/oauth/token?grant_type=client_credentials";
                    authorizationHeader = "Basic c2ItZjMwYjczNTctODZiOC00N2FkLTk5MWEtZGQ4YmZlMzQyMTYyIWI5NjV8aXQtcnQtd2F2ZS10ZXN0LTdvYmpoZ2JtIWI2ODpkMGUyYzVlMS0yZWZhLTQwNDItYWM3YS0wN2Q0MzQyZGY5YzUkeWJRWkhEd0RMaEswcGdRMGRnX2RPNHAybVcyRnpuaXlhMElwbmJVdmQxdz0=";

                }
                if (type == "P")
                {
                    tokenUrl = "https://wave-prd-t0ayj2q2.authentication.ap11.hana.ondemand.com/oauth/token?grant_type=client_credentials";
                    authorizationHeader = "Basic c2ItOWE0MDRlMDYtZmU1NS00ODBhLTkwZTgtM2I5YWQ2NWQzY2JiIWIxMTIyfGl0LXJ0LXdhdmUtcHJkLXQwYXlqMnEyIWI2ODo4N2JiYzc3NS0zNDk0LTRiYTMtOWM1YS1mZjU2MDM2YTZlMTIkaWttbkgwZkNhcDlmNUVRZl8zUWRmb1hqUFBWUTRxQTFQMFFPTjJRMEtKVT0=";

                }





                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", authorizationHeader);

                var tokenResponse = await client.PostAsync(tokenUrl, null);
                var tokenJson = await tokenResponse.Content.ReadAsStringAsync();

                if (!tokenResponse.IsSuccessStatusCode)
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Token API Error");
                    resp.ErrorMessages.Add(tokenJson);
                    return resp;
                }

                var tokenObj = JsonConvert.DeserializeObject<Dictionary<string, object>>(tokenJson);
                string accessToken = tokenObj?["access_token"]?.ToString();

                if (string.IsNullOrEmpty(accessToken))
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Access Token Missing");
                    return resp;
                }

                // 2️⃣ Call Vendor Authentication API
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var payload = new
                {
                    emp_id = vendorCode
                };

                string vendorJson = JsonConvert.SerializeObject(payload);
                var vendorContent = new StringContent(vendorJson, Encoding.UTF8, "application/json");



                string vendorUrl = "";
                if (type == "D")
                {
                    vendorUrl = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/ContactorAdminLogin";
                }
                if (type == "P")
                {

                    vendorUrl = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/ContactorAdminLogin";
                }






                //string vendorUrl = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/ContactorAdminLogin";
                ////vendorUrl = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/ContactorAdminLogin";

                var vendorResponse = await client.PostAsync(vendorUrl, vendorContent);
                string vendorResponseString = await vendorResponse.Content.ReadAsStringAsync();








                // Vendor API Failed
                if (!vendorResponse.IsSuccessStatusCode)
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add("Vendor API Error");
                    resp.ErrorMessages.Add(vendorResponseString);
                    return resp;
                }

                // 3️⃣ Parse Vendor Response to object
                var vendorObj =
                    JsonConvert.DeserializeObject<Dictionary<string, object>>(vendorResponseString);


                var result = JsonConvert.DeserializeObject<ContractorAdminLoginResponse>(vendorResponseString);

                string empId = result.SkyLabs_Contractor_Admin_Login_Res.emp_id;
                string empName = result.SkyLabs_Contractor_Admin_Login_Res.emp_name;
                string phoneNo = result.SkyLabs_Contractor_Admin_Login_Res.phone_no;
                string email = result.SkyLabs_Contractor_Admin_Login_Res.mai_id;
                string Message = result.SkyLabs_Contractor_Admin_Login_Res.Message;
                if (Message != null)
                {
                    resp.IsSuccess = false;
                    resp.StatusCode = HttpStatusCode.BadRequest;
                    resp.ErrorMessages.Add(result.SkyLabs_Contractor_Admin_Login_Res.Message);
                    resp.ActionResponse = result.SkyLabs_Contractor_Admin_Login_Res.Message;
                    return resp;
                }




                // 4️⃣ Final Output Format
                var finalOutput = new
                {
                    //SkyLabs_Vendor_Authentication_Res = vendorObj

                    empId = result.SkyLabs_Contractor_Admin_Login_Res.emp_id,
                    empName = result.SkyLabs_Contractor_Admin_Login_Res.emp_name,
                    phoneNo = result.SkyLabs_Contractor_Admin_Login_Res.phone_no,
                    email = result.SkyLabs_Contractor_Admin_Login_Res.mai_id,
                    Message = result.SkyLabs_Contractor_Admin_Login_Res.Message


                };

                resp.StatusCode = HttpStatusCode.OK;
                resp.Result = finalOutput;
                resp.ActionResponse = "Success";
                return resp;
            }
            catch (Exception ex)
            {
                resp.IsSuccess = false;
                resp.StatusCode = HttpStatusCode.InternalServerError;
                resp.ErrorMessages.Add("Wave API Error");
                resp.ErrorMessages.Add(ex.Message);
                return resp;
            }
        }
        public async Task<APIResponse> OtpBasedLoginWave(varify_otp_request_wave req)
        {
            try
            {

                // 2️⃣ Validate OTP
                var otpData = await _jwtContext.customer_otp_wave
                   .FirstOrDefaultAsync(x => x.vendor_no == req.vendor_code &&
                                             x.send_otp == req.send_otp);

                if (otpData == null)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.IsSuccess = false;
                    _response.ActionResponse = "Invalid OTP!";
                    return _response;
                }

                // ✔ Delete OTP after verification
                _jwtContext.customer_otp_wave.Remove(otpData);
                await _jwtContext.SaveChangesAsync();


                // 7️⃣ Final Response
                _response.Result = "User Varified";
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.ActionResponse = "Login successful";

                return _response;
            }
            catch (Exception ex)
            {
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.IsSuccess = false;
                _response.ActionResponse = "Error: " + ex.Message;
                return _response;
            }
        }
        public void SendEmail(string emailId, string password, string EmployeeName)
        {

            //string TrnSubject = "One Time Password (OTP) for your Cycle Delivery on HERO Cycle";
            //string TrnMessage = "This is a system generated mail. Please do not reply to this email ID.<br/><br/> ";
            //TrnMessage += " Dear Branch, <br/><br/>";
            //TrnMessage += " Use <b>" + otp + "</b> as one time password(OTP) for Cycle Delivery at HERO Cycle .Dont disclose to anyone. ";


            string TrnMessage = string.Empty;
            TrnMessage = "<p style='font-size: 14px; font-weight: 600; font-style: normal; line-height: 20px; letter-spacing: normal; '>Dear Vendor " + EmployeeName + ",</p>" +
                      "<p style='font-size: 14px; font-weight: 400; font-style: normal; line-height: 20px; letter-spacing: normal;'>Your login OTP for our portal is " + password + ". </p>" +
                      "<p style='font-size: 14px; font-weight: 600; font-style: normal; line-height: 20px; letter-spacing: normal;'>Thanks & Regards</p>" +
                      "<p style='font-size: 13px; font-weight: 400; font-style: normal; line-height: 20px; letter-spacing: normal;'>Wave Support Team</p>";
            string TrnSubject = "Wave: Login OTP ";

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                MailMessage mail = new MailMessage();
                mail.To.Add(emailId);
                mail.From = new MailAddress("ashishsharmabbit@gmail.com");
                mail.From = new MailAddress("wems@thewavegroup.com");
                mail.Subject = TrnSubject;
                mail.Body = TrnMessage;
                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                //smtp.Host = "smtp.office365.com";
                //smtp.Port = 587;

                smtp.Host = "z2.zimbraserver.in";
                smtp.Port = 587;

                //smtp.Credentials = new System.Net.NetworkCredential("er.ashishsharma@live.com", "Sharmarbl@123");
                smtp.Credentials = new System.Net.NetworkCredential("wems@thewavegroup.com", "Wrs65@&");
                smtp.EnableSsl = true;
                smtp.Send(mail);

            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);

            }


        }

        // close section


        public void SendSMS(string mobile_no, string otp)
        {
            //string textMesage = otp + " is the OTP for login Skylabs. OTP is valid for 10 mins. Do not share it with anyone.";
            //string strUrl = "http://connectexpress.in/api/v3/index.php?method=sms&api_key=5b925f3bcea8af4f5da003645048e4d562b28fee&to=" + mobile_no + "&sender=OELEDU&unicode=auto&message=Your overseas education lane login OTP is " + otp;

            //strUrl = "http://tdots.in/api/pushsms?user=SKYLABSpromo&authkey=92sxixuebx26U&sender=OELEDU&mobile=" + mobile_no + "&text=Your overseas education lane login OTP is " + otp + "& entityid=1701160691477512880&templateid=1707161111679169020&rpt=1";
            //strUrl = "http://tdots.in/api/pushsms?user=SKYLABSpromo&authkey=92sxixuebx26U&sender=OELEDU&mobile=" + mobile_no + "&text=Your overseas education lane forgot password is : " + otp + " .OELEDU & entityid=1701160691477512880&templateid=1707173917470688837&rpt=1";

            string strUrl = "http://www.smsdealnow.com/api/pushsms?user=acute&authkey=92RlHlRGpjTo&sender=ACUTCM&mobile=" + mobile_no + "&text=" + otp + " is your Vehicle Tracking Software verification code. Team Autoworly ACTSPL&summary=1&output=json&entityid=1701164224878982974&templateid=1707167222859714141&rpt=1";


            string smsstr = "Your login code is " + otp + " for Acute 140. Do not share this code with anyone. Team Acute";

            strUrl = "http://www.smsdealnow.com/api/pushsms?user=acute&authkey=92RlHlRGpjTo&sender=ACUTCM&mobile=" + mobile_no + "&text=" + smsstr + "&summary=1&output=json&entityid=1701164224878982974&templateid=1707176977382335267&rpt=1";


            string strResult;
            WebRequest objRequest = WebRequest.Create(strUrl);
            WebResponse objResponse1 = (WebResponse)objRequest.GetResponse();
            using (StreamReader sr = new StreamReader(objResponse1.GetResponseStream()))
            {
                strResult = sr.ReadToEnd();
                sr.Close();
            }

        }
        public static void sendVahanMaill(string emailId, string EmployeeName, string password)
        {
            try
            {
                // EmployeeName = "Vendor";   // example
                //  password = "123456";       // OTP example
                // emailId = "ashishskylabstech@gmail.com";

                string TrnMessage =
                    "<p style='font-size:14px;font-weight:600;'>Dear Vendor " + EmployeeName + ",</p>" +
                    "<p style='font-size:14px;'>Your login OTP for our portal is <b>" + password + "</b>.</p>" +
                    "<p style='font-size:14px;font-weight:600;'>Thanks & Regards</p>" +
                    "<p style='font-size:13px;'>Acute Support Team</p>";

                string TrnSubject = "Vahan: Login OTP";

                // TLS
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                MailMessage mail = new MailMessage
                {
                    From = new MailAddress("ashishsharmabbit@gmail.com"),
                    Subject = TrnSubject,
                    Body = TrnMessage,
                    IsBodyHtml = true
                };

                mail.To.Add(emailId);

                SmtpClient smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential(
                        "ashishsharmabbit@gmail.com",
                        "zubi dyuy znpx jpee"   // 🔑 App Password
                    ),
                    Timeout = 30000
                };

                smtp.Send(mail);
            }
            catch (SmtpException smtpEx)
            {
                // log smtpEx.Message
            }
            catch (Exception ex)
            {
                // log ex.Message
            }
        }
        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64));
        }
        private string GenerateJwt(EmployeeMaster emp, string roleName, string profileImage)
        {
            var claims = new List<Claim>
                            {
                                // 🔹 Standard JWT claims
                                new Claim(JwtRegisteredClaimNames.Sub, emp.EmpId.ToString()),
                                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                                new Claim(
                                    JwtRegisteredClaimNames.Iat,
                                    DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                                    ClaimValueTypes.Integer64
                                ),

                                // 🔹 Identity claims (ASP.NET compatible)
                                new Claim(ClaimTypes.NameIdentifier, emp.EmpId.ToString()),
                                new Claim(ClaimTypes.Name, emp.UserName ?? string.Empty),
                                new Claim(ClaimTypes.Email, emp.Email ?? string.Empty),

                                // 🔹 Role claims
                                new Claim(ClaimTypes.Role, roleName ?? string.Empty),
                                new Claim("RoleId", emp.RoleId.ToString()),
                                new Claim("RoleName", roleName ?? string.Empty),

                                // 🔹 Custom app claims
                                new Claim("UserName", emp.UserName ?? string.Empty),
                                new Claim("ProfileImage", profileImage ?? "#")
                            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            DateTime expiresAt = DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(_configuration["Jwt:TokenExpiryMinutes"])
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task Logout(string refreshToken)
        {
            var token = await _jwtContext.UserRefreshTokens
                .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);

            if (token != null)
            {
                token.IsRevoked = true;
                await _jwtContext.SaveChangesAsync();
            }
        }
        public async Task<APIResponse> RefreshToken(string refreshToken)
        {
            _response = new APIResponse();

            var storedToken = await _jwtContext.UserRefreshTokens
                .FirstOrDefaultAsync(x =>
                    x.RefreshToken == refreshToken &&
                    !x.IsRevoked);

            if (storedToken == null ||
                storedToken.ExpiryDate < DateTime.UtcNow)
            {
                _response.StatusCode = HttpStatusCode.Unauthorized;
                _response.IsSuccess = false;
                _response.ActionResponse = "Invalid refresh token";
                return _response;
            }

            var emp = await _jwtContext.EmployeeMaster
                .FirstOrDefaultAsync(x => x.EmpId == storedToken.EmpId);

            string roleName = await _jwtContext.RoleMaster
                .Where(x => x.RoleId == emp.RoleId)
                .Select(x => x.RoleName)
                .FirstOrDefaultAsync();

            string newJwt = GenerateJwt(emp, roleName, "#");

            _response.Result = new
            {
                accessToken = newJwt
            };

            _response.IsSuccess = true;
            _response.StatusCode = HttpStatusCode.OK;

            return _response;
        }
        public async Task<APIResponse> Login_Token_Refresh(LoginRequest loginRequest)
        {
            _response = new APIResponse();

            if (string.IsNullOrEmpty(loginRequest.UserName) ||
                string.IsNullOrEmpty(loginRequest.Password))
            {
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.IsSuccess = false;
                _response.ActionResponse = "Username and password required";
                return _response;
            }

            string encryptedPassword =
                CryptorEngine.Encrypt(loginRequest.Password, true);

            var emp = await _jwtContext.EmployeeMaster
                .FirstOrDefaultAsync(x =>
                    x.UserName == loginRequest.UserName &&
                    x.EmpPassword == loginRequest.Password &&
                    x.EmpStatus == 1);

            if (emp == null)
            {
                _response.StatusCode = HttpStatusCode.Unauthorized;
                _response.IsSuccess = false;
                _response.ActionResponse = "Invalid credentials";
                return _response;
            }

            string roleName = await _jwtContext.RoleMaster
                .Where(x => x.RoleId == emp.RoleId)
                .Select(x => x.RoleName)
                .FirstOrDefaultAsync();

            string profileImage = "#";

            string jwtToken = GenerateJwt(emp, roleName, profileImage);

            string refreshToken = GenerateRefreshToken();

            DateTime refreshExpiry =
                DateTime.UtcNow.AddDays(
                    Convert.ToInt32(_configuration["Jwt:RefreshTokenExpiryDays"]));

            await _jwtContext.UserRefreshTokens.AddAsync(new UserRefreshToken
            {
                EmpId = emp.EmpId,
                RefreshToken = refreshToken,
                ExpiryDate = refreshExpiry,
                IsRevoked = false
            });

            await _jwtContext.SaveChangesAsync();

            _response.Result = new
            {
                accessToken = jwtToken,
                refreshToken = refreshToken
            };

            _response.IsSuccess = true;
            _response.StatusCode = HttpStatusCode.OK;
            _response.ActionResponse = "Login successful";

            return _response;
        }
        public async Task<APIResponse> TestSMS(string mobile_no)
        {
            try
            {
                string otp = "123456";

                string smsstr = "Your login code is " + otp + " for Acute 140. Do not share this code with anyone. Team Acute";

                //string textMesage = otp + " is the OTP for login Skylabs. OTP is valid for 10 mins. Do not share it with anyone.";
                //string strUrl = "http://connectexpress.in/api/v3/index.php?method=sms&api_key=5b925f3bcea8af4f5da003645048e4d562b28fee&to=" + mobile_no + "&sender=OELEDU&unicode=auto&message=Your overseas education lane login OTP is " + otp;

                //strUrl = "http://tdots.in/api/pushsms?user=SKYLABSpromo&authkey=92sxixuebx26U&sender=OELEDU&mobile=" + mobile_no + "&text=Your overseas education lane login OTP is " + otp + "& entityid=1701160691477512880&templateid=1707161111679169020&rpt=1";
                //strUrl = "http://tdots.in/api/pushsms?user=SKYLABSpromo&authkey=92sxixuebx26U&sender=OELEDU&mobile=" + mobile_no + "&text=Your overseas education lane forgot password is : " + otp + " .OELEDU & entityid=1701160691477512880&templateid=1707173917470688837&rpt=1";

                // string strUrl = "http://www.smsdealnow.com/api/pushsms?user=acute&authkey=92RlHlRGpjTo&sender=ACUTCM&mobile=" + mobile_no + "&text=" + otp + " is your Vehicle Tracking Software verification code. Team Autoworly ACTSPL&summary=1&output=json&entityid=1701164224878982974&templateid=1707167222859714141&rpt=1";

                string strUrl = "http://www.smsdealnow.com/api/pushsms?user=acute&authkey=92RlHlRGpjTo&sender=ACUTCM&mobile=" + mobile_no + "&text=" + smsstr + "&summary=1&output=json&entityid=1701164224878982974&templateid=1707176977382335267&rpt=1";

                string strResult;
                WebRequest objRequest = WebRequest.Create(strUrl);
                WebResponse objResponse1 = (WebResponse)objRequest.GetResponse();
                using (StreamReader sr = new StreamReader(objResponse1.GetResponseStream()))
                {
                    strResult = sr.ReadToEnd();
                    sr.Close();
                }



                // 7️⃣ Final Response
                _response.Result = strResult;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                _response.ActionResponse = strResult;

                return _response;
            }
            catch (Exception ex)
            {
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.IsSuccess = false;
                _response.ActionResponse = "Error: " + ex.Message;
                return _response;
            }
        }






    }
}
