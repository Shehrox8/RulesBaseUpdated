using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Blazored.SessionStorage;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Rule.Blazor.Data;
using Rule.DalEfCore.Configuration;


namespace Security.Blazor.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly ISessionStorageService _sessionStorage;
        private readonly HttpClient _httpClient;
        //private readonly IHttpContextAccessor _httpContextAccessor;
        ProtectedSessionStorage _ProtectedSessionStore;

        [BindProperty]
        public string UsermailOrUsername { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public string Role { get; set; } = "Dietitian";

        private readonly IConfiguration _Configuration;

        public LoginModel(
            IConfiguration Configuration,
            ISessionStorageService sessionStorage,
            HttpClient httpClient
        //,ProtectedSessionStorage ProtectedSessionStore
        //IHttpContextAccessor httpContextAccessor
        )
        {
            _sessionStorage = sessionStorage;
            _Configuration = Configuration;
            _httpClient = httpClient;
            //_httpContextAccessor = httpContextAccessor;
            //_ProtectedSessionStore = ProtectedSessionStore;
        }

        [BindProperty]
        public string? ErrorText { get; set; }

        public  IActionResult OnPostAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UsermailOrUsername) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorText = "Username/Email and Password are required";
                    return Page();
                }

                if (User.Identity.IsAuthenticated)
                {
                     HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).RunSynchronously();
                }

                // Prepare the JSON payload
                var loginData = new
                {
                    username = UsermailOrUsername,
                    password = Password,
                    //macaddress = "ec:aa:a0:2d:dc:67" // Static MAC address (replace with dynamic value if needed)

                };

                var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");

                // Create the request and add the business token header
                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.vdap.health/Login/login")
                {
                    Content = content
                };
                request.Headers.Add("businesstoken", "sMYZDPra9UKHwdczfYhVwUF/OFld6qfNq885td/ZLzA="); // Add the business token header

                // Send the POST request
                var response =  _httpClient.SendAsync(request).Result;

                if (response.IsSuccessStatusCode)
                {
                    // Read and parse the response
                    var responseContent =  response.Content.ReadAsStringAsync().Result;
                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent);

                    if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.AccessToken))
                    {
                        // Store the access token or other required data
                        HttpContext.Session.SetString("SessionToken", loginResponse.AccessToken);
                        HttpContext.Session.SetInt32("LoginUserId", loginResponse.Data.userID);
                        HttpContext.Session.SetString("Role", Role);
                        TempData["Role"] = Role;
                        TempData["SessionToken"] = loginResponse.AccessToken;
                        TempData["LoginUserId"] = loginResponse.Data.userID;
                        TempData["TargetUrl"] = Url.Content("~/Dietplan");
                        //_sessionService.updateRole(Role);
                        //_ProtectedSessionStore.SetAsync("SessionToken", loginResponse.AccessToken);
                        //_ProtectedSessionStore.SetAsync("LoginUserId", loginResponse.Data.userID);
                        //_ProtectedSessionStore.SetAsync("Role", Role);
                        //if (Role == "Admin")
                        //{
                        //    return LocalRedirect(Url.Content("~/Dietplan"));
                        //}
                        //else
                        //{
                        //    return LocalRedirect(Url.Content("~/Ruleengin"));
                        //}
                        // Redirect to the "rule" page directly
                        //ViewData["SessionScript"] = $@"
                        //            <script>
                        //                sessionStorage.setItem('Role', '{Role}');
                        //                sessionStorage.setItem('SessionToken', '{loginResponse.AccessToken}');
                        //                console.log('Session values set:', sessionStorage.getItem('Role'), sessionStorage.getItem('SessionToken'));
                        //            </script>";
                        return LocalRedirect(Url.Content("~/SessionMidelware"));
                    }
                    else
                    {
                        ErrorText = "Invalid login credentials.";
                        return Page();
                    }
                }
                else
                {
                    ErrorText = "Error in user validation. Server error: " + response.ReasonPhrase;
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ErrorText = "Error in User Validation Server Error: " + ex.Message;
                return Page();
            }
        }

        // Example response class
        private class LoginResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }

            [JsonPropertyName("data")]
            public UserData Data { get; set; }
        }

        private class UserData
        {
            public int id { get; set; }
            public string firstName { get; set; }
            public string lastName { get; set; }
            public string email { get; set; }
            public int roleID { get; set; }
            public int userID { get; set; }
        }
    }
}
