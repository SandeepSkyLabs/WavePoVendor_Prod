using WavePoApiSln.Models.Authority;
using WavePoApiSln.Models.Product;
using WavePoApiSln.Services;

namespace WavePoApiSln.Interfaces
{
    public interface IAuthorityService
    {
        Task<APIResponse> GetAuthorityList();
        Task<APIResponse> AddAuthorityData(AuthorityAddDTO req);
        Task<APIResponse> UpdateAuthorityData(AuthorityEditDTO req);
    }
}
