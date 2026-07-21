//using Microsoft.EntityFrameworkCore;
//using Newtonsoft.Json;
//using System.Net;
//using WavePoApiSln;
//using WavePoApiSln.Context;
//using WavePoApiSln.Models.Taisys;
//using WavePoApiSln.Services;

//namespace WavePoApiSln.HelperClasses
//{
//	public class SimInformation
//	{
//		private readonly JwtContext _context;
//		private readonly HttpClient _httpClient;
//		private const string TaisysApiUrl = "https://paymelon.in/esim/taisys/ACSMVAL";
//		private const string ApiKey = "6hZygzSAnzEyk7d6ATChseoWcoM0gJ8xMpO3egEwobFIcP5RW4qHw8sZztCzv87M";



//		public SimInformation(JwtContext context, HttpClient httpClient)
//		{
//			_context = context;
//			_httpClient = httpClient;
//		}

//		public async Task<APIResponse> UpdateSimInformationAsync(string iccid)
//		{
//			if (string.IsNullOrWhiteSpace(iccid))
//			{
//				return new APIResponse
//				{
//					StatusCode = HttpStatusCode.BadRequest,
//					IsSuccess = false,
//					ActionResponse = "ICCID is required."
//				};
//			}

//			var simData = await _context.vahan_sim_master.FirstOrDefaultAsync(x => x.iccid == iccid);
//			if (simData == null)
//			{
//				return new APIResponse
//				{
//					StatusCode = HttpStatusCode.NotFound,
//					IsSuccess = false,
//					ActionResponse = "SIM not found."
//				};
//			}

//			var requestPayload = new
//			{
//				k1 = ApiKey,
//				k2 = iccid
//			};

//			var request = new HttpRequestMessage(HttpMethod.Post, TaisysApiUrl)
//			{
//				Content = new StringContent(JsonConvert.SerializeObject(requestPayload), Encoding.UTF8, "application/json")
//			};

//			var response = await _httpClient.SendAsync(request);
//			if (!response.IsSuccessStatusCode)
//			{
//				return new APIResponse
//				{
//					StatusCode = response.StatusCode,
//					IsSuccess = false,
//					ActionResponse = "API call failed."
//				};
//			}

//			var jsonResponse = await response.Content.ReadAsStringAsync();
//			var responseWrapper = new
//			{
//				apiResponseCode = string.Empty,
//				apiResponseMsg = string.Empty,
//				sim_Entity_Count = string.Empty,
//				m2m_Service_Provider = string.Empty,
//				resultObj = new List<TaisysSIM>()
//			};

//			var apiResult = JsonConvert.DeserializeAnonymousType(jsonResponse, responseWrapper);
//			var sim = apiResult.resultObj.FirstOrDefault();
//			if (sim == null)
//			{
//				return new APIResponse
//				{
//					StatusCode = HttpStatusCode.NoContent,
//					IsSuccess = false,
//					ActionResponse = "No SIM details found in API response."
//				};
//			}

//			simData.first_sim = sim.primaryMSISDN;
//			simData.first_tsp = sim.primaryTSP;
//			simData.first_status = sim.primaryStatus;
//			simData.second_sim = sim.fallbackMSISDN;
//			simData.second_tsp = sim.fallbackTSP;
//			simData.second_status = sim.fallbackStatus;
//			simData.card_state = sim.cardState;
//			simData.card_status = sim.cardStatus;
//			simData.activated_date = Convert.ToDateTime(sim.activateOn);
//			simData.valid_till_date = Convert.ToDateTime(sim.expiredOn);

//			_context.vahan_sim_master.Update(simData);
//			await _context.SaveChangesAsync();

//			return new APIResponse
//			{
//				StatusCode = HttpStatusCode.OK,
//				IsSuccess = true,
//				ActionResponse = "SIM information updated successfully."
//			};
//		}
//	}
//}