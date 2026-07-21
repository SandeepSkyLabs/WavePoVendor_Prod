using WavePoApiSln.Services;

namespace WavePoApiSln.wave_model
{
    public interface IWaveService
    {
        Task<APIResponse> GetVendorPoHistoryAsync(PORequest Req);
        Task<APIResponse> GetPurchasingDocumentPerSupplierAsync(PODocSupRequest poDocReq);
        Task<APIResponse> GetVendorLedgerAsync(VendorLedgerRequest Req);
        Task<APIResponse> ContractorBillSubmission(ContractorBillRequest Req);
        Task<APIResponse> GetVendorAuthenticationSearchAsync(VendorSearchReq Req);
    }
}
