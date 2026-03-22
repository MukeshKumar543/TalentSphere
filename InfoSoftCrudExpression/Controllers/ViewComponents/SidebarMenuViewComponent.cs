using System.Security.Claims;
using Azure;
using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.ViewComponents
{
    public class SidebarMenuViewComponent : ViewComponent
    {
        private readonly ISidebarMenuItemService _sidebarMenuItemService;

        public SidebarMenuViewComponent(ISidebarMenuItemService sidebarMenuItemService)
        {
            _sidebarMenuItemService = sidebarMenuItemService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                // Get RoleId from claims
                var roleClaim = HttpContext.User.FindFirstValue(ClaimTypes.Role); // or "RoleId"
                int roleId = 0;
                if (!string.IsNullOrEmpty(roleClaim))
                {
                    int.TryParse(roleClaim, out roleId);
                }

                // Check if the user is Admin (adjust RoleId = 1 if needed)
                bool isAdmin = (roleId == 1);

                // Fetch menus from service
                var response = await _sidebarMenuItemService.GetSidebarByRoleAsync(roleId);
                var menuItems = response.Data ?? new List<SidebarMenuItemModel>();

                // Build lookup by ParentId
                var lookup = menuItems.ToLookup(m => m.ParentId);

                // Assign children for each menu
                foreach (var item in menuItems)
                {
                    if (isAdmin)
                    {
                        // Admin sees all children
                        item.Children = lookup[item.Id].ToList();
                    }
                    else
                    {
                        // Non-admin: only children allowed by RoleId
                        item.Children = lookup[item.Id]
                            .Where(c => c.RoleId == roleId)
                            .ToList();
                    }
                }

                // Get root menus (ParentId = null)
                var rootItems = lookup[null].ToList();

                if (!isAdmin)
                {
                    // Remove menus with no allowed children for non-admins
                    rootItems = rootItems
                        .Where(m => m.Children.Any())
                        .ToList();
                }

                return View(rootItems);
            }
            catch
            {
                return View(new List<SidebarMenuItemModel>());
            }
        }


        //public async Task<IViewComponentResult> InvokeAsync()
        //{
        //    try
        //    {
        //        var response = await _sidebarMenuItemService.GetSidebar();
        //        var menuItems = response.Data ?? new List<SidebarMenuItemModel>();
        //        var lookup = menuItems.ToLookup(m => m.ParentId);

        //        foreach (var item in menuItems)
        //        {
        //            item.Children = lookup[item.Id].ToList();
        //        }

        //        if (lookup.Contains(null))
        //        {
        //            var rootItems = lookup[null].ToList();
        //            return View(rootItems);
        //        }
        //        else
        //        {
        //            // No root items found
        //            return View(new List<SidebarMenuItemModel>());
        //        }
        //    }
        //    catch
        //    {
        //        return View(new List<SidebarMenuItemModel>());
        //    }
        //}
    }
}
