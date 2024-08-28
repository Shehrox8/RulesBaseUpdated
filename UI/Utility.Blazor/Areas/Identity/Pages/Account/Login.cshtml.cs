using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Security.Library;
using Utility.Blazor.Models;
using Blazored.SessionStorage;
using Csla;
using Security.DalEfCore;

namespace Security.Blazor.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        //private readonly UserEdit.Factory _userEditFactory;
        //SessionStorage
        private readonly ISessionStorageService _sessionStorage;

        //[BindProperty]
        //public string Username { get; set; } = "";

        [BindProperty]
        public string UsermailOrUsername { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";
        //[BindProperty]
        //public int Id { get; set; } 

        //   [BindProperty]
        //  public Credentials credentials { get; set; }

        IDataPortal<CredentialValidator> credentialValidatorserEditPortal;
        IDataPortal<Credentials> credentialserEditPortal;
        IDataPortal<UserEdit> _userEditPortal;

        public LoginModel(IDataPortal<CredentialValidator> _dportal, IDataPortal<UserEdit> userEditPortal, ISessionStorageService sessionStorage
               , Csla.IDataPortal<Credentials> _cdportal
            //  ,  Credentials _credentials
            )

        {
            credentialValidatorserEditPortal = _dportal;
            _userEditPortal = userEditPortal;
            _sessionStorage = sessionStorage;

              credentialserEditPortal = _cdportal;
            //   credentials = _cdportal.Create("Adminll", "manager");
        }

        //   [BindProperty]
        // public string Username { get; set; } = "";
        // [BindProperty]
        // public string Password { get; set; } = "";
        [BindProperty]
        public string? ErrorText { get; set; }

        private static Dictionary<string, string> Users = new Dictionary<string, string>
    {
      { "rocky", "mypassword" },
      { "andrew", "otherpassword" }
    };


        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ErrorText = "Username/Email and Password is Required";
                    return Page();
                }

                if (User.Identity.IsAuthenticated)
                {
                    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }



                Credentials c = await credentialserEditPortal.CreateAsync(UsermailOrUsername, Password);
                var validator = await credentialValidatorserEditPortal.FetchAsync(c);
                //var validator = await credentialValidatorserEditPortal.FetchAsync(UsermailOrUsername, Password);
                var principal = validator.GetPrincipal();

                var authProperties = new AuthenticationProperties();
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    authProperties
                );

                string username = principal.Identity.Name;
                //if( username != null )
                //{
                //    GlobalUsernameVariable globalUsernameVariable = new GlobalUsernameVariable();
                //    globalUsernameVariable.UserName = username;
                //}
                //SetGlobalVariable(username);

                var useredit = await _userEditPortal.FetchAsync(username);

                HttpContext.Session.SetInt32("SessionUserId", useredit.Id);
                HttpContext.Session.SetString("SessionUsername", useredit.UserName);
                string strUrl = Utility.Blazor.Models.GlobalVariable.Default_Page;
                if(!String.IsNullOrEmpty(strUrl) )
                return LocalRedirect(Url.Content(strUrl));
                else
                    return LocalRedirect(Url.Content("~/login?error = PageNotSet"));
            }
            catch (Exception ex)
            {

                ErrorText = "Invalid Credentials.";
                return null;
                //return Page();
            }
        }
        //public void SetGlobalVariable(string username)
        //{
        //    if (GlobalVariable.AppName == "Security")
        //    {
        //        Security.DalEfCore.GlobalVariable.UserName = username;
        //    }
        //    else if (GlobalVariable.AppName == "Community")
        //    {
        //        Community.DalEfCore.GlobalVariable.UserName = username;
        //    }
        //}

    }
}
