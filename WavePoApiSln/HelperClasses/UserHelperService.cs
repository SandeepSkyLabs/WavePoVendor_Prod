using System.Security.Claims;

namespace WavePoApiSln.HelperClasses
{



    public class UserHelperService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserHelperService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal User => _httpContextAccessor.HttpContext?.User;

        // Get User ID from claim "Id"
        public int GetUserId()
        {
            var userIdString = User?.FindFirst("Id")?.Value;
            return int.TryParse(userIdString, out int userId) ? userId : 0;
        }

        // Get User Name from claim "UserName"
        public string GetUserName()
        {
            return User?.FindFirst("UserName")?.Value ?? string.Empty;
        }

        // Get User Email from claim "Email"
        public string GetUserEmail()
        {
            return User?.FindFirst("Email")?.Value ?? string.Empty;
        }

        // Get Role ID from claim "RoleId"
        public long GetUserRoleId()
        {
            var roleIdString = User?.FindFirst("RoleId")?.Value;
            return long.TryParse(roleIdString, out long roleId) ? roleId : 0;
        }

        // Get Department ID from claim "DeptId"
        public long GetUserDeptId()
        {
            var deptIdString = User?.FindFirst("DeptId")?.Value;
            return long.TryParse(deptIdString, out long deptId) ? deptId : 0;
        }
    }

}
