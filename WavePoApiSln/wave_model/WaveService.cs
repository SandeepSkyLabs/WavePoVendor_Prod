using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using WavePoApiSln.Context;
using WavePoApiSln.Services;

namespace WavePoApiSln.wave_model
{
    public class WaveService : IWaveService
    {
        private readonly JwtContext _jwtContext;
        protected APIResponse _response;
        private readonly IConfiguration _configuration;
        public WaveService(JwtContext jwtContext, IConfiguration configuration)
        {
            _jwtContext = jwtContext;
            _response = new();
            _configuration = configuration;
        }
        private async Task<string> GenerateTokenAsync()
        {
            string tokenUrl = "https://wave-test-7objhgbm.authentication.ap11.hana.ondemand.com/oauth/token?grant_type=client_credentials";


            try
            {
                using var client = new HttpClient();

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", "Basic c2ItZjMwYjczNTctODZiOC00N2FkLTk5MWEtZGQ4YmZlMzQyMTYyIWI5NjV8aXQtcnQtd2F2ZS10ZXN0LTdvYmpoZ2JtIWI2ODpkMGUyYzVlMS0yZWZhLTQwNDItYWM3YS0wN2Q0MzQyZGY5YzUkeWJRWkhEd0RMaEswcGdRMGRnX2RPNHAybVcyRnpuaXlhMElwbmJVdmQxdz0=");
                //client.DefaultRequestHeaders.Add("Authorization", "Basic c2ItOWE0MDRlMDYtZmU1NS00ODBhLTkwZTgtM2I5YWQ2NWQzY2JiIWIxMTIyfGl0LXJ0LXdhdmUtcHJkLXQwYXlqMnEyIWI2ODo4N2JiYzc3NS0zNDk0LTRiYTMtOWM1YS1mZjU2MDM2YTZlMTIkaWttbkgwZkNhcDlmNUVRZl8zUWRmb1hqUFBWUTRxQTFQMFFPTjJRMEtKVT0=");

                var response = await client.PostAsync(tokenUrl, null);
                string resp = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("Token fetch failed: " + resp);

                var tokenObj = JsonConvert.DeserializeObject<dynamic>(resp);
                return tokenObj.access_token;
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating token: " + ex.Message);
            }
        }

        private async Task<string> GenerateTokenAsyncProd()
        {
            string tokenUrl = "https://wave-prd-t0ayj2q2.authentication.ap11.hana.ondemand.com/oauth/token?grant_type=client_credentials";


            try
            {
                using var client = new HttpClient();

                client.DefaultRequestHeaders.Clear();
                //client.DefaultRequestHeaders.Add("Authorization", "Basic c2ItZjMwYjczNTctODZiOC00N2FkLTk5MWEtZGQ4YmZlMzQyMTYyIWI5NjV8aXQtcnQtd2F2ZS10ZXN0LTdvYmpoZ2JtIWI2ODpkMGUyYzVlMS0yZWZhLTQwNDItYWM3YS0wN2Q0MzQyZGY5YzUkeWJRWkhEd0RMaEswcGdRMGRnX2RPNHAybVcyRnpuaXlhMElwbmJVdmQxdz0=");
                client.DefaultRequestHeaders.Add("Authorization", "Basic c2ItOWE0MDRlMDYtZmU1NS00ODBhLTkwZTgtM2I5YWQ2NWQzY2JiIWIxMTIyfGl0LXJ0LXdhdmUtcHJkLXQwYXlqMnEyIWI2ODo4N2JiYzc3NS0zNDk0LTRiYTMtOWM1YS1mZjU2MDM2YTZlMTIkaWttbkgwZkNhcDlmNUVRZl8zUWRmb1hqUFBWUTRxQTFQMFFPTjJRMEtKVT0=");

                var response = await client.PostAsync(tokenUrl, null);
                string resp = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("Token fetch failed: " + resp);

                var tokenObj = JsonConvert.DeserializeObject<dynamic>(resp);
                return tokenObj.access_token;
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating token: " + ex.Message);
            }
        }

        public class SkyLabsVendorPoHistoryResponse
        {
            public SkyLabsVendorPoHistoryReportRe SkyLabs_Vendor_Po_history_Report_Res { get; set; }
        }
        public async Task<APIResponse> GetVendorPoHistoryAsync(PORequest req)
        {
            try
            {
                string token = "";

                req.apitype = _configuration["WaveApi:UrlType"];
                if (req.apitype == "D")
                {
                    token = await GenerateTokenAsync();
                }

                if (req.apitype == "P")
                {
                    token = await GenerateTokenAsyncProd();
                }

                string url = "";

                if (req.apitype == "D")
                {
                    url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/VendorPohistoryReport";
                }
                if (req.apitype == "P")
                {

                    url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/VendorPohistoryReport";
                }

                using var client = new HttpClient();

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Add("Cookie", "sap-usercontext=sap-client=120");

                var payload = new
                {
                    Vendor_Code = req.Vendor_Code,
                    PO_Date_from = req.PO_Date_from.ToString("MMMM yyyy dd"),
                    Po_Date_to = req.Po_Date_to.ToString("MMMM yyyy dd")
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                var jsonResp = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new APIResponse
                    {
                        StatusCode = response.StatusCode,
                        IsSuccess = false,
                        ActionResponse = jsonResp
                    };
                }

                // Matches your model structure
                var result =
                    JsonConvert.DeserializeObject<SkyLabsVendorPoHistoryReportRe>(jsonResp);

                return new APIResponse
                {
                    StatusCode = HttpStatusCode.OK,
                    IsSuccess = true,
                    Result = result,
                    ActionResponse = "Success"
                };
            }
            catch (Exception ex)
            {
                return new APIResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    IsSuccess = false,
                    ActionResponse = ex.Message
                };
            }
        }
        public async Task<APIResponse> GetPurchasingDocumentPerSupplierAsync(PODocSupRequest req)
        {
            try
            {
                string token = "";
                req.apitype = _configuration["WaveApi:UrlType"];
                if (req.apitype == "D")
                {
                    token = await GenerateTokenAsync();
                }
                if (req.apitype == "P")
                {
                    token = await GenerateTokenAsyncProd();
                }

                //string url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/PurchasingDocumentperSupplier";
                ////url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/PurchasingDocumentperSupplier";


                string url = "";

                if (req.apitype == "D")
                {
                    url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/PurchasingDocumentperSupplier";
                }
                if (req.apitype == "P")
                {

                    url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/PurchasingDocumentperSupplier";
                }




                using var client = new HttpClient();

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Add("Cookie", "sap-usercontext=sap-client=120");

                var payload = new
                {
                    Supplier_from = req.Supplier_from,
                    Supplier_to = req.Supplier_to,
                    Purchasing_Organization_from = req.Purchasing_Organization_from,
                    Purchasing_Organization_to = req.Purchasing_Organization_to,
                    Scope_of_List = req.Scope_of_List,
                    Selection_Parameters_from = req.Selection_Parameters_from,
                    Selection_Parameters_to = req.Selection_Parameters_to,
                    Document_Type_from = req.Document_Type_from,
                    Document_Type_to = req.Document_Type_to,
                    Purchasing_Group_from = req.Purchasing_Group_from,
                    Purchasing_Group_to = req.Purchasing_Group_to,
                    Plant_from = req.Plant_from,
                    Plant_to = req.Plant_to,
                    Item_Category_from = req.Item_Category_from,
                    Item_Category_to = req.Item_Category_to,
                    Account_Assignment_Category_from = req.Account_Assignment_Category_from,
                    Account_Assignment_Category_to = req.Account_Assignment_Category_to,
                    //Delivery_Date_from = req.Delivery_Date_from,
                    //Delivery_Date_to = req.Delivery_Date_to,
                    Delivery_Date_from = req.Delivery_Date_from ?? "",
                    Delivery_Date_to = req.Delivery_Date_to ?? "",
                    //Validity_Key_Date = req.Validity_Key_Date,
                    Validity_Key_Date = req.Validity_Key_Date ?? "",
                    Range_of_Coverage_to = req.Range_of_Coverage_to,
                    Document_Number_from = req.Document_Number_from,
                    Document_Number_to = req.Document_Number_to,
                    Material_from = req.Material_from,
                    Material_to = req.Material_to,
                    Material_Group_from = req.Material_Group_from,
                    Material_Group_to = req.Material_Group_to,
                    //Document_Date_from = req.Document_Date_from,
                    //Document_Date_to = req.Document_Date_to,
                    Document_Date_from = req.Document_Date_from ?? "",
                    Document_Date_to = req.Document_Date_to ?? "",
                    Intern_Article_No_EAN_UPC_from = req.Intern_Article_No_EAN_UPC_from,
                    Intern_Article_No_EAN_UPC_to = req.Intern_Article_No_EAN_UPC_to,
                    Suppliers_Material_Number_from = req.Suppliers_Material_Number_from,
                    Suppliers_Material_Number_to = req.Suppliers_Material_Number_to,
                    Supplier_Subrange_from = req.Supplier_Subrange_from,
                    Supplier_Subrange_to = req.Supplier_Subrange_to,
                    Promotion_from = req.Promotion_from,
                    Promotion_to = req.Promotion_to,
                    Season_from = req.Season_from,
                    Season_to = req.Season_to,
                    Season_Year_from = req.Season_Year_from,
                    Season_Year_to = req.Season_Year_to,
                    Short_Text = req.Short_Text,
                    Supplier_Name = req.Supplier_Name
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                var jsonResp = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new APIResponse
                    {
                        StatusCode = response.StatusCode,
                        IsSuccess = false,
                        ActionResponse = jsonResp
                    };
                }

                // Matches your model structure
                var result = JsonConvert.DeserializeObject<PurchasingDocumentPerSupplierModel>(jsonResp);

                return new APIResponse
                {
                    StatusCode = HttpStatusCode.OK,
                    IsSuccess = true,
                    Result = result,
                    ActionResponse = "Success"
                };
            }
            catch (Exception ex)
            {
                return new APIResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    IsSuccess = false,
                    ActionResponse = ex.Message
                };
            }
        }
        public async Task<APIResponse> GetVendorLedgerAsync(VendorLedgerRequest req)
        {
            try
            {
                string token = "";
                req.apitype = _configuration["WaveApi:UrlType"];
                if (req.apitype == "D")
                {
                    token = await GenerateTokenAsync();
                }
                if (req.apitype == "P")
                {
                    token = await GenerateTokenAsyncProd();
                }

                //string url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/PurchasingDocumentperSupplier";
                //url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/VendorLedger";
                ////url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/VendorLedger";




                string url = "";

                if (req.apitype == "D")
                {
                    url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/VendorLedger";
                }
                if (req.apitype == "P")
                {

                    url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/VendorLedger";
                }






                using var client = new HttpClient();

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Add("Cookie", "sap-usercontext=sap-client=120");

                var payload = new
                {
                    Vendor_account_from = req.Vendor_account_from ?? "",
                    Vendor_account_to = req.Vendor_account_to ?? "",
                    company_code_from = req.company_code_from ?? "",
                    company_code_to = req.company_code_to ?? "",

                    open_a1_key_dt1 = req.open_a1_key_dt1 ?? "",
                    open_at_key_dt2 = req.open_at_key_dt2 ?? "",

                    Clearing_date_from = req.Clearing_date_from ?? "",
                    Clearing_date_to = req.Clearing_date_to ?? "",

                    posting_dt_from = req.posting_dt_from ?? "",
                    posting_dt_to = req.posting_dt_to ?? "",

                    open_item = req.open_item ?? "",
                    cleared_item = req.cleared_item ?? "",
                    All_item = req.All_item ?? "",
                    Normal_item = req.Normal_item ?? "",
                    Special_Gl_transaction = req.Special_Gl_transaction ?? "",
                    Noted_item = req.Noted_item ?? "",
                    Customer_item = req.Customer_item ?? "",
                    Parked_item = req.Parked_item ?? ""

                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                var jsonResp = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new APIResponse
                    {
                        StatusCode = response.StatusCode,
                        IsSuccess = false,
                        ActionResponse = jsonResp
                    };
                }

                // Matches your model structure
                var result = JsonConvert.DeserializeObject<SkyLabsVendorLedgerResModel>(jsonResp);

                return new APIResponse
                {
                    StatusCode = HttpStatusCode.OK,
                    IsSuccess = true,
                    Result = result,
                    ActionResponse = "Success"
                };
            }
            catch (Exception ex)
            {
                return new APIResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    IsSuccess = false,
                    ActionResponse = ex.Message
                };
            }
        }
        // on 07 may 2026 by sandeep
        public async Task<APIResponse> ContractorBillSubmission(ContractorBillRequest req)
        {
            try
            {


                string token = "";
                req.apitype = _configuration["WaveApi:UrlType"];
                if (req.apitype == "D")
                {
                    token = await GenerateTokenAsync();
                }
                if (req.apitype == "P")
                {
                    token = await GenerateTokenAsyncProd();
                }




                //string url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/ContractorBillSubmission";
                ////url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/ContractorBillSubmission";// live
                ////url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/ContractorBillSubmission";


                string url = "";

                if (req.apitype == "D")
                {
                    url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLabs/ContractorBillSubmission";
                }
                if (req.apitype == "P")
                {

                    url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLabs/ContractorBillSubmission";
                }






                using var client = new HttpClient();

                //token = "eyJ0eXAiOiJKV1QiLCJqaWQiOiJkb2VKSytTcmphelMwdlY0OGs1R0ZpYlZrMFl3U0ZDL3NsUWFMa0FKSGY0PSIsImFsZyI6IlJTMjU2Iiwiamt1IjoiaHR0cHM6Ly93YXZlLXByZC10MGF5ajJxMi5hdXRoZW50aWNhdGlvbi5hcDExLmhhbmEub25kZW1hbmQuY29tL3Rva2VuX2tleXMiLCJraWQiOiJkZWZhdWx0LWp3dC1rZXktLTc5NDk5ODM5MyJ9.eyJzdWIiOiJzYi05YTQwNGUwNi1mZTU1LTQ4MGEtOTBlOC0zYjlhZDY1ZDNjYmIhYjExMjJ8aXQtcnQtd2F2ZS1wcmQtdDBheWoycTIhYjY4IiwiaXNzIjoiaHR0cHM6Ly93YXZlLXByZC10MGF5ajJxMi5hdXRoZW50aWNhdGlvbi5hcDExLmhhbmEub25kZW1hbmQuY29tL29hdXRoL3Rva2VuIiwiYXV0aG9yaXRpZXMiOlsidWFhLnJlc291cmNlIiwiaXQtcnQtd2F2ZS1wcmQtdDBheWoycTIhYjY4LkVTQk1lc3NhZ2luZy5zZW5kIl0sImNsaWVudF9pZCI6InNiLTlhNDA0ZTA2LWZlNTUtNDgwYS05MGU4LTNiOWFkNjVkM2NiYiFiMTEyMnxpdC1ydC13YXZlLXByZC10MGF5ajJxMiFiNjgiLCJhdWQiOlsic2ItOWE0MDRlMDYtZmU1NS00ODBhLTkwZTgtM2I5YWQ2NWQzY2JiIWIxMTIyfGl0LXJ0LXdhdmUtcHJkLXQwYXlqMnEyIWI2OCIsInVhYSIsIml0LXJ0LXdhdmUtcHJkLXQwYXlqMnEyIWI2OC5FU0JNZXNzYWdpbmciXSwiZXh0X2F0dHIiOnsiZW5oYW5jZXIiOiJYU1VBQSIsInN1YmFjY291bnRpZCI6IjcwOGVhYmE4LWZiZTEtNDIyZi05ZWVkLWVkNzZkMzAwOTQ1YSIsInpkbiI6IndhdmUtcHJkLXQwYXlqMnEyIiwic2VydmljZWluc3RhbmNlaWQiOiI5YTQwNGUwNi1mZTU1LTQ4MGEtOTBlOC0zYjlhZDY1ZDNjYmIifSwiemlkIjoiNzA4ZWFiYTgtZmJlMS00MjJmLTllZWQtZWQ3NmQzMDA5NDVhIiwiZ3JhbnRfdHlwZSI6ImNsaWVudF9jcmVkZW50aWFscyIsImF6cCI6InNiLTlhNDA0ZTA2LWZlNTUtNDgwYS05MGU4LTNiOWFkNjVkM2NiYiFiMTEyMnxpdC1ydC13YXZlLXByZC10MGF5ajJxMiFiNjgiLCJzY29wZSI6WyJ1YWEucmVzb3VyY2UiLCJpdC1ydC13YXZlLXByZC10MGF5ajJxMiFiNjguRVNCTWVzc2FnaW5nLnNlbmQiXSwiZXhwIjoxNzc5MTcyMjMwLCJpYXQiOjE3NzkxNjgwMzAsImp0aSI6IjRjYmZkNzE4Y2QzMjRhZjZiYmVkMjQxMDBlYWFkMDQ4IiwicmV2X3NpZyI6ImNkN2I5YmY3IiwiY2lkIjoic2ItOWE0MDRlMDYtZmU1NS00ODBhLTkwZTgtM2I5YWQ2NWQzY2JiIWIxMTIyfGl0LXJ0LXdhdmUtcHJkLXQwYXlqMnEyIWI2OCJ9.KjnIB2Xq8-0kiVerKw0KyKdxcWEtqNAaH0tmMZkrhOMQRpes_VlOt5NjMRzDpMy89ORZ_CtMcIU3UnyupChrTV1Cu2jqBIVUejNL0-vN0RKv76w28FUfTtnJjZsODmohKGhVr0ubBfRbQLWo04js6i7pugRsOJ0a0jUPKk6uggkHrUFNi3Jb1qFYte5hD9KNiUVuUuLvMNBIKhZKjf1OG4EgqEW3nf30S9inR7VYmUv_p8CbNgfH9qznedjPwKnEki3h4blY2rDGYgHdsgDvoAzxdXlW8OqIZZtNrkDn7JqfQnkglpVNwb7Pjg7iLSMKY0T2gv-IXHDGyRluAIeUcA";

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Add("Cookie", "sap-usercontext=sap-client=120");

                var payload = new
                {
                    Purch_doc_from = req.Purch_doc_from,
                    Purch_doc_to = req.Purch_doc_to,
                    date_from = Convert.ToDateTime(req.date_from).ToString("MMMM yyyy dd"),
                    date_to = Convert.ToDateTime(req.date_to).ToString("MMMM yyyy dd"),
                    vendor_No = req.vendor_No
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                var jsonResp = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new APIResponse
                    {
                        StatusCode = response.StatusCode,
                        IsSuccess = false,
                        ActionResponse = jsonResp
                    };
                }

                // Matches your model structure
                var result =
                    JsonConvert.DeserializeObject<ContractorBillSubmissionResponse>(jsonResp);

                return new APIResponse
                {
                    StatusCode = HttpStatusCode.OK,
                    IsSuccess = true,
                    Result = result,
                    ActionResponse = "Success"
                };
            }
            catch (Exception ex)
            {
                return new APIResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    IsSuccess = false,
                    ActionResponse = ex.Message
                };
            }
        }

        public async Task<APIResponse> GetVendorAuthenticationSearchAsync(VendorSearchReq req)
        {
            try
            {
                int checkinput = 0;


                if (req.Vendor_Code != null || req.Vendor_Code != "")
                {
                    checkinput++;
                }

                if (req.Vendor_Name != null || req.Vendor_Name != "")
                {
                    checkinput++;
                }

                if (checkinput == 0)
                {
                    return new APIResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        IsSuccess = false,
                        ActionResponse = "Invalid Input"
                    };
                }



                string token = "";
                req.apitype = _configuration["WaveApi:UrlType"];
                if (req.apitype == "D")
                {
                    token = await GenerateTokenAsync();
                }
                if (req.apitype == "P")
                {
                    token = await GenerateTokenAsyncProd();
                }

                string url = "";
                if (req.apitype == "P")
                {
                    url = "https://wave-prd-t0ayj2q2.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/PRD/SkyLab/VendorAuthentication";
                }
                if (req.apitype == "D")
                {
                    url = "https://wave-test-7objhgbm.it-cpi004-rt.cfapps.ap11.hana.ondemand.com/http/DEV/SkyLab/VendorAuthentication";
                }

                using var client = new HttpClient();

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Add("Cookie", "sap-usercontext=sap-client=120");

                var payload = new
                {
                    Vendor_Code = req.Vendor_Code,
                    Vendor_Name = req.Vendor_Name
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                var jsonResp = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new APIResponse
                    {
                        StatusCode = response.StatusCode,
                        IsSuccess = false,
                        ActionResponse = jsonResp
                    };
                }

                // Matches your model structure
                var result = JsonConvert.DeserializeObject<VendorAuthenticationResponse>(jsonResp);

                return new APIResponse
                {
                    StatusCode = HttpStatusCode.OK,
                    IsSuccess = true,
                    Result = result,
                    ActionResponse = "Success"
                };
            }
            catch (Exception ex)
            {
                return new APIResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    IsSuccess = false,
                    ActionResponse = ex.Message
                };
            }
        }
    }
}