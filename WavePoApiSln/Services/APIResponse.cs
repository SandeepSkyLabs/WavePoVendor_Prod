using System.Net;
using WavePoApiSln.Models.ReportSection;

namespace WavePoApiSln.Services
{
    public class APIResponse
    {
        public APIResponse()
        {
            ErrorMessages = new List<string>();
        }
        public HttpStatusCode StatusCode { get; set; }
        public bool IsSuccess { get; set; } = true;
        public List<string> ErrorMessages { get; set; }
        public object Result { get; set; }
        public string ActionResponse { get; set; }

        public bool IsValid { get; set; } = true;

    }


    public class APILoginResponse
    {
        public APILoginResponse()
        {
            ErrorMessages = new List<string>();
        }
        public HttpStatusCode StatusCode { get; set; }
        public bool IsSuccess { get; set; } = true;
        public List<string> ErrorMessages { get; set; }
        public object Result { get; set; }
        public object MenuAccessObj { get; set; }
        public string ActionResponse { get; set; }
    }
    public class APIPaginationSearchingResponse
    {
        public APIPaginationSearchingResponse()
        {
            ErrorMessages = new List<string>();
        }
        public HttpStatusCode StatusCode { get; set; }
        public bool IsSuccess { get; set; } = true;
        public List<string> ErrorMessages { get; set; }
        public object Result { get; set; }
        public string ActionResponse { get; set; }

        public int? totalCount { get; set; } = 0;
        public int? totalPages { get; set; } = 0;
        public int? currentPage { get; set; } = 0;
        public int? pageSize { get; set; } = 0;
    }
    public class APIResponseAddMoney
    {
        public APIResponseAddMoney()
        {
            ErrorMessages = new List<string>();
        }
        public HttpStatusCode StatusCode { get; set; }
        public bool IsSuccess { get; set; } = true;
        public List<string> ErrorMessages { get; set; }
        public object Result { get; set; }
        public string ActionResponse { get; set; }
        public bool IsValid { get; set; } = true;
        public string receiver_Name { get; set; }
        public string razorpay_key { get; set; }

    }


    public class APIReportResponse
    {
        public APIReportResponse()
        {
            ErrorMessages = new List<string>();
        }
        public HttpStatusCode StatusCode { get; set; }
        public bool IsSuccess { get; set; } = true;
        public List<string> ErrorMessages { get; set; }
        public object Result { get; set; }
        public List<VahanDataReportDTO>? NotFoundImeis { get; set; }
        public string ActionResponse { get; set; }
        public bool IsValid { get; set; } = true;

    }
}
