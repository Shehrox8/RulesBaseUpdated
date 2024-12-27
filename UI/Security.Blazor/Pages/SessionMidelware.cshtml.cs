using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Blazored.SessionStorage;
using Csla;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Components;
using Rule.Blazor.Data;

namespace Rule.Blazor.Pages
{
    public class SessionMidelwareModel : PageModel
    {
        private NavigationManager _Navigation;
      private  StateManagementService _stateManagementService;
        public SessionMidelwareModel(NavigationManager Navigation,
                  StateManagementService stateManagementService) { 
            _Navigation = Navigation;
            _stateManagementService = stateManagementService;
        }
        public async Task OnGetAsync()
        {     // Store session data in sessionStorage (using JavaScript interop)
              //string strUrl = Utility.Blazor.Models.GlobalVariable.Default_Page;
              // Redirect to the Blazor component page
              //_Navigation.NavigateTo("/blazorComponent");
         //   await _stateManagementService.SetIntAsync("SessionUserId",Convert.ToInt32 (TempData["SessionUserId"]));
            string? strUrl = TempData["TargetUrl"].ToString(); //await _stateManagementService.GetItemAsync("TargetUrl");
        //return  LocalRedirect(Url.Content(strUrl));
            //_Navigation.NavigateTo(strUrl);
        }
    }
}
