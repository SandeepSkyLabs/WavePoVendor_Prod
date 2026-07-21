using WavePoApiSln.Models.MenuSection;
using WavePoApiSln.Models.User;
using WavePoApiSln.Services;

namespace WavePoApiSln. Interfaces
{
    public interface IMenuService
    {
        Task<APIResponse> GetMenuListbyRoldID(long roleId);
        Task<APIResponse> GetMenuListbyUserID(long roleId, int user_id, bool is_web);
        Task<APIResponse> CreateMenuMaster(CreateMenuDto req);
        Task<APIResponse> EditMenuMaster(EditMenuDto req);
        Task<APIResponse> DeleteMenuMaster(DeleteMenuDto req);
        Task<APIPaginationSearchingResponse> GetMenuMasterList(GetMenuMasterListRequest req);
        Task<APIResponse> GetParentMenuDropdownList();
    }
}
