using Microsoft.EntityFrameworkCore;
using System.Net;
using WavePoApiSln.Context;
using WavePoApiSln.Data;
using WavePoApiSln.Interfaces;
using WavePoApiSln.Models.MenuSection;

namespace WavePoApiSln.Services
{
    public class MenuService : IMenuService
    {
        private readonly JwtContext _jwtContext;
        protected APIResponse _response;

        protected APIPaginationSearchingResponse _paginationresponse;
        public MenuService(JwtContext jwtContext)
        {
            _jwtContext = jwtContext;
            _response = new();
            _paginationresponse = new();
        }



        public async Task<APIResponse> GetMenuListbyUserID(long roleId, int user_id, bool isWeb)
        {
            APIResponse response = new();

            try
            {
                // Fetch active menu master ordered for display (include "/" urls as they can be parent menus)
                //var menuData = await _jwtContext.VahanMenuMaster
                //    .Where(x => x.IsActive && x.is_web == isWeb)
                //    .Select(x => new
                //    {
                //        x.MenuId,
                //        x.MenuName,
                //        x.ParentId,
                //        x.Url,
                //        x.Icon,
                //        x.OrderNo
                //    })
                //    .OrderBy(x => x.OrderNo)
                //    .ToListAsync();


                var menuData = await (
                                from a in _jwtContext.VahanMenuMaster
                                join b in _jwtContext.vahan_role_menu_maping
                                    on a.MenuId equals b.fk_menu_id
                                where a.IsActive
                                      && a.is_web == isWeb
                                      && b.fk_role_id == roleId
                                orderby a.OrderNo
                                select new
                                {
                                    a.MenuId,
                                    a.MenuName,
                                    a.ParentId,
                                    a.Url,
                                    a.Icon,
                                    a.OrderNo
                                }
                            ).ToListAsync();



                // Fetch only active, non-deleted access records for this role+user
                var accessData = await _jwtContext.role_menu_user_access_master
                    .Where(x => x.fk_role_id == roleId && x.fk_user_id == user_id
                                && x.is_active && !x.is_deleted)
                    .ToListAsync();

                // Convert access to dictionary for O(1) lookup
                var accessDict = accessData.ToDictionary(x => x.fk_menu_id);

                // Build flat list; exclude menus where no_access is set or view_access is false
                var flatList = menuData
                    .Select(m =>
                    {
                        accessDict.TryGetValue(m.MenuId, out var access);

                        // no_access flag overrides everything
                        bool hasView = access != null && !access.no_access && access.view_access;

                        return new MenuViewModel
                        {
                            id = m.MenuId,
                            name = m.MenuName,
                            path = m.Url == "/" ? null : m.Url,
                            iconPath = m.Icon ?? "",
                            fk_role_id = roleId,
                            view_access = hasView,
                            add_access = hasView && (access?.add_access ?? false),
                            edit_access = hasView && (access?.edit_access ?? false),
                            delete_access = hasView && (access?.delete_access ?? false),
                            subNav = new List<MenuViewModel>(),
                            ParentId = m.ParentId
                        };
                    })
                    .ToList();

                // Build hierarchy
                var lookup = flatList.ToDictionary(x => x.id);
                List<MenuViewModel> rootMenus = new();

                foreach (var item in flatList)
                {
                    if (item.ParentId == 0)
                    {
                        rootMenus.Add(item);
                    }
                    else if (lookup.TryGetValue(item.ParentId, out var parent) && item.view_access)
                    {
                        parent.subNav.Add(item);
                    }
                }

                // Keep only root menus that the user can view, or that have at least one visible child
                rootMenus = rootMenus
                    .Where(x => x.view_access || x.subNav.Any())
                    .ToList();

                // Clear ParentId from response
                foreach (var item in flatList)
                    item.ParentId = 0;

                if (rootMenus.Any())
                {
                    response.StatusCode = HttpStatusCode.OK;
                    response.IsSuccess = true;
                    response.Result = rootMenus;
                    response.ActionResponse = "Data Fetched Successfully";
                }
                else
                {
                    response.StatusCode = HttpStatusCode.NoContent;
                    response.IsSuccess = false;
                    response.Result = null;
                    response.ActionResponse = "No Data";
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.IsSuccess = false;
                response.ErrorMessages = new List<string> { ex.Message };
            }

            return response;
        }



        public async Task<APIResponse> GetMenuListbyRoldID(long roleId)
        {
            var menuData = await _jwtContext.VahanMenuMaster.ToListAsync();
            var accessData = await _jwtContext.role_menu_user_access_master
                               .Where(x => x.fk_role_id == roleId)
                               .ToListAsync();

            var result = menuData
                .Where(m => m.ParentId == 0)
                .Select(m =>
                {
                    var access = accessData.FirstOrDefault(a => a.fk_menu_id == m.MenuId);

                    return new MenuViewModel
                    {
                        id = m.MenuId,
                        name = m.MenuName,
                        path = m.Url,
                        iconPath = m.Icon ?? "",

                        fk_role_id = roleId,
                        view_access = access?.view_access ?? false,
                        add_access = access?.add_access ?? false,
                        edit_access = access?.edit_access ?? false,
                        delete_access = access?.delete_access ?? false,

                        subNav = menuData
                            .Where(c => c.ParentId == m.MenuId)
                            .Select(c =>
                            {
                                var childAccess = accessData.FirstOrDefault(a => a.fk_menu_id == c.MenuId);

                                return new MenuViewModel
                                {
                                    id = c.MenuId,
                                    name = c.MenuName,
                                    path = c.Url,
                                    iconPath = c.Icon ?? "",
                                    fk_role_id = roleId,
                                    view_access = childAccess?.view_access ?? false,
                                    add_access = childAccess?.add_access ?? false,
                                    edit_access = childAccess?.edit_access ?? false,
                                    delete_access = childAccess?.delete_access ?? false,
                                    subNav = new List<MenuViewModel>()
                                };
                            })
                            .Where(x => x.view_access == true) // 🔥 only visible menus
                            .ToList()
                    };
                })
                .Where(x => x.view_access == true || x.subNav.Any()) // parent show if child visible
                .ToList();

            if (result != null && result.Count > 0)
            {
                _response.ActionResponse = "Data Fetched Successfully";
                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
            }

            else
            {
                _response.ActionResponse = "No  Data";
                _response.Result = null;
                _response.StatusCode = HttpStatusCode.NoContent;
                _response.IsSuccess = false;

            }
            return _response;
        }

        public async Task<APIResponse> CreateMenuMaster(CreateMenuDto req)
        {
            try
            {
                if (req == null || string.IsNullOrWhiteSpace(req.MenuName))
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ActionResponse = "Menu name is required";
                    _response.IsSuccess = false;
                    return _response;
                }

                // prevent duplicate menu name under the same parent
                var exists = await _jwtContext.VahanMenuMaster
                    .AnyAsync(x => x.MenuName == req.MenuName && x.ParentId == req.ParentId);

                if (exists)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ActionResponse = "A menu with the same name already exists under this parent";
                    _response.IsSuccess = false;
                    return _response;
                }

                var menu = new VahanMenuMaster
                {
                    MenuName = req.MenuName,
                    ParentId = req.ParentId,
                    Url = req.Url ?? string.Empty,
                    Icon = req.Icon ?? string.Empty,
                    IsActive = req.IsActive,
                    CreatedDate = DateTime.Now,
                    OrderNo = req.OrderNo,
                    MenuId = _jwtContext.VahanMenuMaster.Any() ? _jwtContext.VahanMenuMaster.Max(x => x.MenuId) + 1 : 1 // auto-increment logic
                };

                await _jwtContext.VahanMenuMaster.AddAsync(menu);
                await _jwtContext.SaveChangesAsync();

                _response.Result = menu;
                _response.StatusCode = HttpStatusCode.OK;
                _response.ActionResponse = "Menu created successfully";
                _response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ActionResponse = "Data Error: " + ex.Message;
                _response.IsSuccess = false;
            }

            return _response;
        }

        public async Task<APIResponse> EditMenuMaster(EditMenuDto req)
        {
            try
            {
                if (req == null || req.MenuId <= 0)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ActionResponse = "Invalid menu id";
                    _response.IsSuccess = false;
                    return _response;
                }

                var menu = await _jwtContext.VahanMenuMaster
                    .FirstOrDefaultAsync(x => x.MenuId == req.MenuId);

                if (menu == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ActionResponse = "Menu not found";
                    _response.IsSuccess = false;
                    return _response;
                }

                // prevent duplicate name under same parent (excluding self)
                var duplicate = await _jwtContext.VahanMenuMaster
                    .AnyAsync(x => x.MenuName == req.MenuName
                                && x.ParentId == req.ParentId
                                && x.MenuId != req.MenuId);

                if (duplicate)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ActionResponse = "A menu with the same name already exists under this parent";
                    _response.IsSuccess = false;
                    return _response;
                }

                menu.MenuName = req.MenuName;
                menu.ParentId = req.ParentId;
                menu.Url = req.Url ?? string.Empty;
                menu.Icon = req.Icon ?? string.Empty;
                menu.IsActive = req.IsActive;
                menu.OrderNo = req.OrderNo;

                _jwtContext.VahanMenuMaster.Update(menu);
                await _jwtContext.SaveChangesAsync();

                _response.Result = menu;
                _response.StatusCode = HttpStatusCode.OK;
                _response.ActionResponse = "Menu updated successfully";
                _response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ActionResponse = "Data Error: " + ex.Message;
                _response.IsSuccess = false;
            }

            return _response;
        }

        public async Task<APIResponse> DeleteMenuMaster(DeleteMenuDto req)
        {
            try
            {
                if (req == null || req.MenuId <= 0)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ActionResponse = "Invalid menu id";
                    _response.IsSuccess = false;
                    return _response;
                }

                var menu = await _jwtContext.VahanMenuMaster
                    .FirstOrDefaultAsync(x => x.MenuId == req.MenuId);

                if (menu == null)
                {
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ActionResponse = "Menu not found";
                    _response.IsSuccess = false;
                    return _response;
                }

                // prevent deleting a parent that still has children
                var hasChildren = await _jwtContext.VahanMenuMaster
                    .AnyAsync(x => x.ParentId == req.MenuId);

                if (hasChildren)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ActionResponse = "Cannot delete a parent menu that has sub-menus. Remove sub-menus first.";
                    _response.IsSuccess = false;
                    return _response;
                }

                // soft-delete: mark inactive instead of physical delete
                menu.IsActive = false;
                _jwtContext.VahanMenuMaster.Update(menu);
                await _jwtContext.SaveChangesAsync();

                _response.Result = null;
                _response.StatusCode = HttpStatusCode.OK;
                _response.ActionResponse = "Menu deleted successfully";
                _response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ActionResponse = "Data Error: " + ex.Message;
                _response.IsSuccess = false;
            }

            return _response;
        }

        public async Task<APIPaginationSearchingResponse> GetMenuMasterList(GetMenuMasterListRequest req)
        {
            try
            {
                int page = (req?.page ?? 1) < 1 ? 1 : (req?.page ?? 1);
                int pageSize = (req?.pageSize ?? 20) < 1 ? 20 : (req?.pageSize ?? 20);
                if (pageSize > 100) pageSize = 100;

                // base query: self left-join to resolve parent name
                var query = from a in _jwtContext.VahanMenuMaster
                            join b in _jwtContext.VahanMenuMaster
                                on a.ParentId equals b.MenuId into gj
                            from b in gj.DefaultIfEmpty()
                            select new
                            {
                                MenuId = a.MenuId,
                                MenuName = a.MenuName,
                                ParentId = a.ParentId,
                                Url = a.Url,
                                Icon = a.Icon,
                                IsActive = a.IsActive,
                                OrderNo = a.OrderNo,
                                ParentMenuId = b != null ? (int?)b.MenuId : null,
                                ParentMenuName = b != null ? b.MenuName : null,
                                MenuStatus = a.ParentId == 0 ? "Parent" : "Child"
                            };

                // search: MenuName or ParentMenuName
                if (!string.IsNullOrWhiteSpace(req?.search))
                {
                    var s = req.search.Trim().ToLower();
                    query = query.Where(x =>
                        x.MenuName.ToLower().Contains(s) ||
                        (x.ParentMenuName != null && x.ParentMenuName.ToLower().Contains(s)));
                }

                // filter by MenuStatus ("Parent" / "Child")
                //if (!string.IsNullOrWhiteSpace(req?.menuStatus))
                //    query = query.Where(x => x.MenuStatus == req.menuStatus);

                // filter by IsActive
                //if (req?.isActive.HasValue == true)
                //    query = query.Where(x => x.IsActive == req.isActive.Value);

                int totalCount = await query.CountAsync();
                int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var result = await query
                    .OrderBy(x => x.ParentId)
                    .ThenBy(x => x.OrderNo)
                    .ThenBy(x => x.MenuName)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (result.Any())
                {
                    //_response.Result = new
                    //{
                    //    data = result,
                    //    pagination = new
                    //    {
                    //        totalCount,
                    //        totalPages,
                    //        currentPage = page,
                    //        pageSize
                    //    }
                    //};

                    _paginationresponse.Result = result;
                    _paginationresponse.totalCount = totalCount;
                    _paginationresponse.totalPages = totalPages;
                    _paginationresponse.currentPage = page;
                    _paginationresponse.pageSize = pageSize;

                    _paginationresponse.StatusCode = HttpStatusCode.OK;
                    _paginationresponse.ActionResponse = "Data Fetched Successfully";
                    _paginationresponse.IsSuccess = true;


                }
                else
                {
                    _paginationresponse.Result = null;
                    _paginationresponse.StatusCode = HttpStatusCode.NoContent;
                    _paginationresponse.ActionResponse = "No Data";
                    _paginationresponse.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                _paginationresponse.StatusCode = HttpStatusCode.BadRequest;
                _paginationresponse.ActionResponse = "Data Error: " + ex.Message;
                _paginationresponse.IsSuccess = false;
            }

            return _paginationresponse;
        }


        public async Task<APIResponse> GetParentMenuDropdownList()
        {

            var result = (from a in _jwtContext.VahanMenuMaster
                          where a.ParentId == 0


                          select new
                          {
                              MenuId = a.MenuId,
                              MenuName = a.MenuName,
                              ParentId = a.ParentId,
                              Url = a.Url,
                              Icon = a.Icon,
                              IsActive = a.IsActive,


                          })
                          .OrderBy(x => x.MenuName)
                          .ToList();


            if (result != null && result.Count > 0)
            {
                _response.ActionResponse = "Data Fetched Successfully";
                _response.Result = result;
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
            }

            else
            {
                _response.ActionResponse = "No  Data";
                _response.Result = null;
                _response.StatusCode = HttpStatusCode.NoContent;
                _response.IsSuccess = false;

            }
            return _response;
        }
    }
}
