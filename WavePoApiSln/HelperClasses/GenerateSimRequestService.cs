//using Newtonsoft.Json;
//using System.Text;
//using System.Text.Json;
//using WavePoApiSln.Context;
//using WavePoApiSln.Models.SimActivationSection;
//using WavePoApiSln.Models.Taisys;

//namespace WavePoApiSln.HelperClasses
//{
//    public class GenerateSimRequestService
//    {
//        private readonly JwtContext _context;
//        private readonly HttpClient _httpClient;

//        //private const string TaisysActivationApiUrl = "https://preprod.taisys.in/esimV2/api-req/cust-upld";
//        //private const string TaisysRequestStatusApiUrl = "https://preprod.taisys.in/esimV2/api-req/sim-status";
//        //private const string TaisysGetDeviceDetailsApiUrl = "https://preprod.taisys.in/esimV2/api-whitelabel/get-details";



//        private const string TaisysActivationApiUrl = "https://apiesim.taisys.in/esim/api-req/cust-upld";
//        private const string TaisysRequestStatusApiUrl = "https://apiesim.taisys.in/esim/api-req/sim-status";
//        private const string TaisysGetDeviceDetailsApiUrl = "https://apiesim.taisys.in/esim/client/v1/get-device-details";
//        private const string TaisysGetDeviceDetailsApiUrlV2 = "https://apiesim.taisys.in/esim/client/v1/customer/get-device-details";

//        //private const string Client_ID = "rOWyFL12ZBQiXWV7NZpCFRnKT";
//        //private const string Client_Secret = "b8Veq-2DWzB-renDT-8RbuA-HusUd";


//        private const string Client_ID = "THk28DCEYj4VrriJ3XQOq5m9m";
//        private const string Client_Secret = "IY3Aa-Dz9Kl-CqC6W-YNd2O-z93tp";





//        public GenerateSimRequestService(JwtContext context, HttpClient httpClient)
//        {
//            _context = context;
//            _httpClient = httpClient;
//        }

//        public async Task<SimStatusApiResponse> GetSimStatusAsync(string requestId)
//        {
//            using var httpClient = new HttpClient();

//            // Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);

//            // JSON Body
//            var requestObj = new SimStatusRequest
//            {
//                reqId = requestId
//            };

//            var jsonContent = new StringContent(
//                JsonConvert.SerializeObject(requestObj),
//                Encoding.UTF8,
//                "application/json"
//            );

//            var response = await httpClient.PostAsync(TaisysRequestStatusApiUrl, jsonContent);

//            response.EnsureSuccessStatusCode();

//            var resultContent = await response.Content.ReadAsStringAsync();

//            return JsonConvert.DeserializeObject<SimStatusApiResponse>(resultContent);
//        }
//        public async Task<TaisysGetDetailsResponse> GetSimDetailsAsync(string iccid)
//        {
//            using var httpClient = new HttpClient();

//            // Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);

//            // Request body
//            var requestObj = new TaisysGetDetailsRequest
//            {
//                DeviceIccid = new List<string> { iccid }
//            };

//            var jsonContent = new StringContent(
//                JsonConvert.SerializeObject(requestObj),
//                Encoding.UTF8,
//                "application/json"
//            );

//            var response = await httpClient.PostAsync(TaisysGetDeviceDetailsApiUrlV2, jsonContent);

//            response.EnsureSuccessStatusCode();

//            var responseJson = await response.Content.ReadAsStringAsync();

//            return JsonConvert.DeserializeObject<TaisysGetDetailsResponse>(responseJson);
//        }

//        // tested
//        public async Task<ApiSimActionResponse> GenerateActivationRequest_BS(string iccid)
//        {
//            ApiSimActionResponse apiResponse;

//            using var httpClient = new HttpClient();
//            using var form = new MultipartFormDataContent();

//            // 🔹 Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);

//            void Add(string name, string value)
//                => form.Add(new StringContent(value ?? string.Empty), name);

//            // 🔹 Form-data (HARDCODED – matches Postman exactly)
//            Add("action", "BS");
//            Add("Iccid", iccid);
//            Add("PO_Number", "");
//            Add("deviceImei", "");
//            Add("deviceEsn", "");
//            Add("deviceMake", "");
//            Add("deviceModel", "");
//            Add("engineNumber", "");
//            Add("registrationNumber", "");
//            Add("Single/Dual_status", "D");
//            Add("PlanName", "250MB_100SMS");
//            Add("Validity", "1");
//            Add("Project", "");
//            Add("RTO_State", "");
//            Add("Device_type", "VTS");
//            Add("custodianName", "");
//            Add("custodianMobNumber", "");
//            Add("poiType", "");
//            Add("poiNumber", "");
//            Add("poaType", "");
//            Add("poaNumber", "");
//            Add("AddressProofPath", "");
//            Add("IDProofS3Path", "");
//            Add("pan_S3_path", "");
//            Add("Address", "");
//            Add("City", "");
//            Add("Pincode", "");
//            Add("IP1", "192.168.1.164");
//            Add("IP2", "");
//            Add("IP3", "");
//            Add("IP4", "");
//            Add("Mob_1", "8953275221");
//            Add("Mob_2", "");
//            Add("Mob_3", "");
//            Add("Mob_4", "");
//            Add("Profile", "A");

//            // 🔹 Call API
//            var response = await httpClient.PostAsync(
//                TaisysActivationApiUrl, form);

//            response.EnsureSuccessStatusCode();

//            var json = await response.Content.ReadAsStringAsync();

//            // 🔹 Deserialize response
//            apiResponse = JsonConvert.DeserializeObject<ApiSimActionResponse>(json);

//            return apiResponse;
//        }
//        public async Task<ApiSimActionResponse> GenerateActivationRequest_BSTP(string iccid)
//        {
//            ApiSimActionResponse apiResponse;

//            using var httpClient = new HttpClient();
//            using var form = new MultipartFormDataContent();

//            // 🔹 Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);

//            void Add(string name, string value)
//                => form.Add(new StringContent(value ?? string.Empty), name);

//            // 🔹 Form-data (EXACT Postman mapping)
//            Add("action", "BSTP");
//            Add("Iccid", iccid);
//            Add("PO_Number", "");
//            Add("deviceImei", "");
//            Add("deviceEsn", "");
//            Add("deviceMake", "");
//            Add("deviceModel", "");
//            Add("engineNumber", "");
//            Add("registrationNumber", "");
//            Add("Single/Dual_status", "D");
//            Add("PlanName", "250MB_100SMS");
//            Add("Validity", "1");
//            Add("Project", "");
//            Add("RTO_State", "");
//            Add("Device_type", "VTS");
//            Add("custodianName", "");
//            Add("custodianMobNumber", "");
//            Add("poiType", "");
//            Add("poiNumber", "");
//            Add("poaType", "");
//            Add("poaNumber", "");
//            Add("AddressProofPath", "");
//            Add("IDProofS3Path", "");
//            Add("pan_S3_path", "");
//            Add("Address", "");
//            Add("City", "");
//            Add("Pincode", "");
//            Add("IP1", "");
//            Add("IP2", "");
//            Add("IP3", "");
//            Add("IP4", "");
//            Add("Mob_1", "");
//            Add("Mob_2", "");
//            Add("Mob_3", "");
//            Add("Mob_4", "");
//            Add("Profile", "A");

//            // 🔹 API Call
//            var response = await httpClient.PostAsync(
//                "https://preprod.taisys.in/esimV2/api-req/cust-upld",
//                form
//            );

//            var json = await response.Content.ReadAsStringAsync();

//            if (!response.IsSuccessStatusCode)
//                throw new Exception($"TAISYS Error: {json}");

//            // 🔹 Deserialize
//            apiResponse = JsonConvert.DeserializeObject<ApiSimActionResponse>(json);

//            return apiResponse;
//        }   
//        public async Task<ApiSimActionResponse> GenerateActivationRequest_OP(EsimBootstrapRequest req)
//        {

//            ApiFileLogger.Log("========= REQUEST START =========");



//            using var httpClient = new HttpClient();
//            using var form = new MultipartFormDataContent();

//            // 🔹 Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);


//            ApiFileLogger.Log($"HEADER | Client_ID = {Client_ID}");
//            ApiFileLogger.Log($"HEADER | Client_Secret = {Client_Secret}");





//            //void Add(string key, string value)
//            //    => form.Add(new StringContent(value ?? string.Empty), key);


//            void Add(string key, string value)
//            {
//                var finalValue = value ?? string.Empty;

//                form.Add(new StringContent(finalValue), key);

//                // ✅ LOG EVERY FIELD
//                ApiFileLogger.Log($"FORM_FIELD | {key} = {finalValue}");
//            }


//            req.RTO_State = "UP";

//            string req_validity = decimal.Parse(req.Validity).ToString("0.##");


//            // 🔹 EXACT field mapping
//            Add("action", "OP");
//            Add("Iccid", req.Iccid);
//            Add("PO_Number", "");
//            Add("deviceImei", req.DeviceImei);
//            Add("deviceEsn", req.DeviceEsn);
//            Add("deviceMake", req.DeviceMake);
//            Add("deviceModel", req.DeviceModel);
//            Add("engineNumber", "");
//            Add("registrationNumber", "");
//            Add("Single/Dual_status", "D");
//            //Add("PlanName", "250MB_100SMS");
//            Add("PlanName", req.PlanName);
//            //Add("Validity", req.Validity);
//            Add("Validity", req_validity);
//            Add("Project", "AIS140");
//            Add("RTO_State", req.RTO_State);//"UP"
//            Add("Device_type", "VTS");
//            Add("custodianName", req.CustodianName);
//            Add("custodianMobNumber", req.CustodianMobNumber);
//            Add("poiType", "");
//            Add("poiNumber", "");
//            Add("poaType", "");
//            Add("poaNumber", "");
//            Add("AddressProofPath", "");
//            Add("IDProofS3Path", "");
//            Add("pan_S3_path", "");
//            Add("Address", req.Address);
//            Add("City", req.City);
//            Add("Pincode", req.Pincode);

//            Add("IP1", req.IP1);
//            Add("IP2", req.IP2);
//            Add("IP3", req.IP3);
//            Add("IP4", req.IP4);
//            Add("Mob_1", req.Mob_1);
//            Add("Mob_2", req.Mob_2);

//            Add("Mob_3", "");
//            Add("Mob_4", "");
//            Add("Profile", req.Profile);

//            // 🔹 API Call
//            //var response = await httpClient.PostAsync("https://preprod.taisys.in/esimV2/api-req/cust-upld", form);

//            //var json = await response.Content.ReadAsStringAsync();

//            //if (!response.IsSuccessStatusCode)
//            //    throw new Exception($"TAISYS Error: {json}");

//            //return JsonConvert.DeserializeObject<ApiSimActionResponse>(json);




//            try
//            {
//                var response = await httpClient.PostAsync(TaisysActivationApiUrl, form);

//                ApiFileLogger.Log($"HTTP_STATUS = {(int)response.StatusCode}");

//                var responseText = await response.Content.ReadAsStringAsync();

//                ApiFileLogger.Log($"RESPONSE_BODY = {responseText}");
//                ApiFileLogger.Log("========= REQUEST END =========");

//                response.EnsureSuccessStatusCode();

//                return JsonConvert.DeserializeObject<ApiSimActionResponse>(responseText);
//            }
//            catch (Exception ex)
//            {
//                ApiFileLogger.Log($"ERROR = {ex.Message}");
//                ApiFileLogger.Log($"STACKTRACE = {ex.StackTrace}");
//                ApiFileLogger.Log("========= REQUEST FAILED =========");
//                throw;
//            }









//        }
//        public async Task<ApiSimActionResponse> GenerateActivationRequest_OPTP(string iccid, string monthId)
//        {
//            ApiSimActionResponse apiResponse;

//            using var httpClient = new HttpClient();
//            using var form = new MultipartFormDataContent();

//            // 🔹 Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);

//            void Add(string name, string value)
//                => form.Add(new StringContent(value ?? string.Empty), name);

//            // 🔹 Form-data (EXACT Postman mapping)
//            Add("action", "OPTP");
//            Add("Iccid", iccid);
//            Add("PO_Number", "");
//            Add("deviceImei", "");
//            Add("deviceEsn", "");
//            Add("deviceMake", "");
//            Add("deviceModel", "");
//            Add("engineNumber", "");
//            Add("registrationNumber", "");
//            Add("Single/Dual_status", "");
//            Add("PlanName", "250MB_100SMS");
//            Add("Validity", monthId);
//            Add("Project", "OTHERS");
//            Add("RTO_State", "");
//            Add("Device_type", "");
//            Add("custodianName", "");
//            Add("custodianMobNumber", "");
//            Add("poiType", "");
//            Add("poiNumber", "");
//            Add("poaType", "");
//            Add("poaNumber", "");
//            Add("AddressProofPath", "");
//            Add("IDProofS3Path", "");
//            Add("pan_S3_path", "");
//            Add("Address", "");
//            Add("City", "");
//            Add("Pincode", "");
//            Add("IP1", "");
//            Add("IP2", "");
//            Add("IP3", "");
//            Add("IP4", "");
//            Add("Mob_1", "");
//            Add("Mob_2", "");
//            Add("Mob_3", "");
//            Add("Mob_4", "");
//            Add("Profile", "A+B");

//            // 🔹 API Call
//            var response = await httpClient.PostAsync(
//                "https://preprod.taisys.in/esimV2/api-req/cust-upld",
//                form
//            );

//            var json = await response.Content.ReadAsStringAsync();

//            if (!response.IsSuccessStatusCode)
//                throw new Exception($"TAISYS Error: {json}");

//            // 🔹 Deserialize
//            apiResponse = JsonConvert.DeserializeObject<ApiSimActionResponse>(json);

//            return apiResponse;
//        }
//        public async Task<ApiSimActionResponse> GenerateActivationRequest_RN(string iccid, string monthId)
//        {
//            ApiSimActionResponse apiResponse;

//            using var httpClient = new HttpClient();
//            using var form = new MultipartFormDataContent();

//            // 🔹 Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);

//            void Add(string name, string value)
//                => form.Add(new StringContent(value ?? string.Empty), name);

//            // 🔹 Form-data (EXACT Postman mapping)
//            Add("action", "RN");
//            Add("Iccid", iccid);
//            Add("PO_Number", "");
//            Add("deviceImei", "");
//            Add("deviceEsn", "");
//            Add("deviceMake", "");
//            Add("deviceModel", "");
//            Add("engineNumber", "");
//            Add("registrationNumber", "");
//            Add("Single/Dual_status", "");
//            Add("PlanName", "250MB_100SMS");
//            Add("Validity", monthId);
//            Add("Project", "OTHERS");
//            Add("RTO_State", "");
//            Add("Device_type", "");
//            Add("custodianName", "");
//            Add("custodianMobNumber", "");
//            Add("poiType", "");
//            Add("poiNumber", "");
//            Add("poaType", "");
//            Add("poaNumber", "");
//            Add("AddressProofPath", "");
//            Add("IDProofS3Path", "");
//            Add("pan_S3_path", "");
//            Add("Address", "");
//            Add("City", "");
//            Add("Pincode", "");
//            Add("IP1", "");
//            Add("IP2", "");
//            Add("IP3", "");
//            Add("IP4", "");
//            Add("Mob_1", "");
//            Add("Mob_2", "");
//            Add("Mob_3", "");
//            Add("Mob_4", "");
//            Add("Profile", "A+B");

//            // 🔹 API Call
//            var response = await httpClient.PostAsync(
//                "https://preprod.taisys.in/esimV2/api-req/cust-upld",
//                form
//            );

//            var json = await response.Content.ReadAsStringAsync();

//            if (!response.IsSuccessStatusCode)
//                throw new Exception($"TAISYS Error: {json}");

//            // 🔹 Deserialize
//            apiResponse = JsonConvert.DeserializeObject<ApiSimActionResponse>(json);

//            return apiResponse;
//        }
//        public async Task<ApiSimActionResponse> GenerateActivationRequest_RAC(string iccid, string monthId)
//        {
//            ApiSimActionResponse apiResponse;

//            using var httpClient = new HttpClient();
//            using var form = new MultipartFormDataContent();

//            // 🔹 Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);

//            void Add(string name, string value)
//                => form.Add(new StringContent(value ?? string.Empty), name);

//            // 🔹 Form-data (EXACT Postman mapping)
//            Add("action", "RAC");
//            Add("Iccid", iccid);
//            Add("PO_Number", "");
//            Add("deviceImei", "");
//            Add("deviceEsn", "");
//            Add("deviceMake", "");
//            Add("deviceModel", "");
//            Add("engineNumber", "");
//            Add("registrationNumber", "");
//            Add("Single/Dual_status", "");
//            Add("PlanName", "250MB_100SMS");
//            Add("Validity", monthId);
//            Add("Project", "OTHERS");
//            Add("RTO_State", "");
//            Add("Device_type", "");
//            Add("custodianName", "");
//            Add("custodianMobNumber", "");
//            Add("poiType", "");
//            Add("poiNumber", "");
//            Add("poaType", "");
//            Add("poaNumber", "");
//            Add("AddressProofPath", "");
//            Add("IDProofS3Path", "");
//            Add("pan_S3_path", "");
//            Add("Address", "");
//            Add("City", "");
//            Add("Pincode", "");
//            Add("IP1", "");
//            Add("IP2", "");
//            Add("IP3", "");
//            Add("IP4", "");
//            Add("Mob_1", "");
//            Add("Mob_2", "");
//            Add("Mob_3", "");
//            Add("Mob_4", "");
//            Add("Profile", "A+B");

//            // 🔹 API Call
//            var response = await httpClient.PostAsync(
//                "https://preprod.taisys.in/esimV2/api-req/cust-upld",
//                form
//            );

//            var json = await response.Content.ReadAsStringAsync();

//            if (!response.IsSuccessStatusCode)
//                throw new Exception($"TAISYS Error: {json}");

//            // 🔹 Deserialize
//            apiResponse = JsonConvert.DeserializeObject<ApiSimActionResponse>(json);

//            return apiResponse;
//        }


//        // common function for BS/BSTP/OPTP/RN/RAC
//        public async Task<ApiSimActionResponse> GenerateActivationRequest_Common(EsimBootstrapRequest req)
//        {

//            ApiFileLogger.Log("========= REQUEST START =========");



//            ApiSimActionResponse apiResponse;

//            using var httpClient = new HttpClient();
//            using var form = new MultipartFormDataContent();

//            // 🔹 Headers
//            httpClient.DefaultRequestHeaders.Add("Client_ID", Client_ID);
//            httpClient.DefaultRequestHeaders.Add("Client_Secret", Client_Secret);


//            ApiFileLogger.Log($"HEADER | Client_ID = {Client_ID}");
//            ApiFileLogger.Log($"HEADER | Client_Secret = {Client_Secret}");

//            void Add(string key, string value)
//            {
//                var finalValue = value ?? string.Empty;

//                form.Add(new StringContent(finalValue), key);

//                // ✅ LOG EVERY FIELD
//                ApiFileLogger.Log($"FORM_FIELD | {key} = {finalValue}");
//            }




//            //void Add(string name, string value)
//            //    => form.Add(new StringContent(value ?? string.Empty), name);

//            // 🔹 Form-data (HARDCODED – matches Postman exactly)
//            Add("action", req.Action);
//            Add("Iccid", req.Iccid);
//            Add("PO_Number", "");
//            Add("deviceImei", "");
//            Add("deviceEsn", "");
//            Add("deviceMake", "");
//            Add("deviceModel", "");           
//            Add("engineNumber", "");
//            Add("registrationNumber", "");
//            Add("Single/Dual_status", "D");
//            Add("PlanName", req.PlanName);
//            Add("Validity", req.Validity);
//            Add("Project", "");
//            Add("RTO_State", "");
//            Add("Device_type", "VTS");
//            Add("custodianName", "");
//            Add("custodianMobNumber", "");
//            Add("poiType", "");
//            Add("poiNumber", "");
//            Add("poaType", "");
//            Add("poaNumber", "");
//            Add("AddressProofPath", "");
//            Add("IDProofS3Path", "");
//            Add("pan_S3_path", "");
//            Add("Address", "");
//            Add("City", "");
//            Add("Pincode", "");
//            Add("IP1",req.IP1);
//            Add("IP2", req.IP2);
//            Add("IP3", req.IP3);
//            Add("IP4", req.IP4);
//            Add("Mob_1", req.Mob_1);
//            Add("Mob_2", req.Mob_2);
//            Add("Mob_3", "");
//            Add("Mob_4", "");
//            Add("Profile", req.Profile);

//            //// 🔹 Call API
//            //var response = await httpClient.PostAsync(
//            //    TaisysActivationApiUrl, form);

//            //response.EnsureSuccessStatusCode();

//            //var json = await response.Content.ReadAsStringAsync();

//            //// 🔹 Deserialize response
//            //apiResponse = JsonConvert.DeserializeObject<ApiSimActionResponse>(json);

//            //return apiResponse;



//            try
//            {
//                var response = await httpClient.PostAsync(TaisysActivationApiUrl, form);

//                ApiFileLogger.Log($"HTTP_STATUS = {(int)response.StatusCode}");

//                var responseText = await response.Content.ReadAsStringAsync();

//                ApiFileLogger.Log($"RESPONSE_BODY = {responseText}");
//                ApiFileLogger.Log("========= REQUEST END =========");

//                response.EnsureSuccessStatusCode();

//                return JsonConvert.DeserializeObject<ApiSimActionResponse>(responseText);
//            }
//            catch (Exception ex)
//            {
//                ApiFileLogger.Log($"ERROR = {ex.Message}");
//                ApiFileLogger.Log($"STACKTRACE = {ex.StackTrace}");
//                ApiFileLogger.Log("========= REQUEST FAILED =========");
//                throw;
//            }





//        }

//    }

//}

