using Blazored.SessionStorage;
using Google.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace Rule.Blazor.Data
{
    /*  public class UserScopeService
      {
          //public System.Security.Principal.IIdentity identity { get; set; }
           public string UserName { get; private set; }
          //        public string UserIp { get; private set; }

          //public void Initialize(HttpContext httpContext)
          //{
          //    if (httpContext == null) return;
          //    //identity = httpContext.User.Identity;
          //    UserName = httpContext.User.Identity.Name;
          //    //         UserAgent = httpContext.Request.Headers["User-Agent"];
          //    //        UserIp = httpContext.Connection.RemoteIpAddress?.ToString();
          //}


          public void UpdateSession(string httpContext)
          {
              if (httpContext == null) return;
              //   identity = httpContext.User.Identity;
              UserName = httpContext;//.User.Identity.Name;
          }

      }*/


    /*
public class UserSessionService
    {
        private readonly ISessionStorageService _sessionStorage;

        public UserSessionService(ISessionStorageService sessionStorage)
        {
            _sessionStorage = sessionStorage;
        }

        
        public  async Task<string> UserName()
        {
            
               return await _sessionStorage.GetItemAsync<string>("UserName") ?? "Guest";
         }
        public async Task<string> RoleName()
        {
           return await _sessionStorage.GetItemAsync<string>("UserRole") ?? "Viewer";
        }
        public async Task SetSessionAsync(string userName, string userRole)
        {
            
            await .SetItemAsync("UserName", userName);
            await _sessionStorage.SetItemAsync("UserRole", userRole);
        }

        public async Task ClearSessionAsync()
        {
           
            await _sessionStorage.RemoveItemAsync("UserName");
            await _sessionStorage.RemoveItemAsync("UserRole");
        }
    }
    */



    //using Microsoft.JSInterop;
    //using System.Threading.Tasks;

    //namespace Utility.Blazor.Services
    //{
    public class StateManagementService
    {
        private readonly IJSRuntime _jsRuntime;
        IHttpContextAccessor _httpContextAccessor;
        public static string? WebServer = "Kestrel";
        public static string _storageType = "sessionStorage";

        public StateManagementService(IJSRuntime jsRuntime,
            IHttpContextAccessor httpContextAccessor)
        {
            _jsRuntime = jsRuntime;
            _httpContextAccessor = httpContextAccessor;

            // if (WebServer == "IIS")
            //   _storageType = "sessionStorage";
            //else if (WebServer == "Kestrel")
            //    _storageType = "HttpContext";

        }
        public async Task SetIntAsync(string key, int value)
        {
            await SetIntAsync(_storageType, key, value);
        }
        public async Task SetIntAsync(string storageType, string key, int value)
        {
            if (storageType != "localStorage" &&
                storageType != "sessionStorage" &&
                storageType != "HttpContext"
    )
                throw new ArgumentException("Invalid storage type. Use 'localStorage' or 'sessionStorage'.");
            if (storageType == "localStorage" ||
                storageType == "sessionStorage")
                await _jsRuntime.InvokeVoidAsync($"{storageType}.setItem", key, value);
            else
                _httpContextAccessor.HttpContext.Session.SetInt32(key, value);

        }

        public async Task<int?> GetIntAsync(string key)
        {
            return await GetIntAsync(_storageType, key);
        }
        public async Task<int?> GetIntAsync(string storageType, string key)
        {
            int? value = null;
            if (storageType != "localStorage" &&
            storageType != "sessionStorage" &&
            storageType != "HttpContext")
                throw new ArgumentException("Invalid storage type. Use 'localStorage' or 'sessionStorage'.");
            if (storageType == "localStorage" ||
                storageType == "sessionStorage")
            {
                var value1 = await _jsRuntime.InvokeAsync<string>($"{storageType}.getItem", key);
                if (int.TryParse(value1, out var result))
                {
                    value = result;
                }
            }
            else
                value = _httpContextAccessor.HttpContext?.Session.GetInt32(key);

            return value;
        }

        public async Task<string> GetItemAsync(string key)
        {
            return await GetItemAsync(_storageType, key);

        }
        // Get an item from browser storage
        public async Task<string> GetItemAsync(string storageType, string key)
        {
            if (storageType != "localStorage" &&
                storageType != "sessionStorage" &&
                storageType != "HttpContext")
                throw new ArgumentException("Invalid storage type. Use 'localStorage' or 'sessionStorage'.");
            if (storageType == "localStorage" ||
                storageType == "sessionStorage")
                return await _jsRuntime.InvokeAsync<string>($"{storageType}.getItem", key);
            else
                return _httpContextAccessor.HttpContext?.Session.GetString(key);
        }


        public async Task SetItemAsync(string key, string value)
        {
            await SetItemAsync(_storageType, key, value);
        }

        // Set an item in browser storage
        public async Task SetItemAsync(string storageType, string key, string value)
        {
            if (storageType != "localStorage" &&
                storageType != "sessionStorage" &&
                storageType != "HttpContext"
                )
                throw new ArgumentException("Invalid storage type. Use 'localStorage' or 'sessionStorage'.");
            if (storageType == "localStorage" ||
                storageType == "sessionStorage")
                await _jsRuntime.InvokeVoidAsync($"{storageType}.setItem", key, value);
            else
                _httpContextAccessor.HttpContext.Session.SetString(key, value);
        }



        public async Task RemoveItemAsync(string key)
        {
            await RemoveItemAsync(key);
        }

        // Remove an item from browser storage
        public async Task RemoveItemAsync(string storageType, string key)
        {
            if (storageType != "localStorage" &&
                storageType != "sessionStorage" &&
                storageType != "HttpContext")
                throw new ArgumentException("Invalid storage type. Use 'localStorage' or 'sessionStorage'.");
            if (storageType == "localStorage" ||
               storageType == "sessionStorage")
                await _jsRuntime.InvokeVoidAsync($"{storageType}.removeItem", key);
            else
                _httpContextAccessor.HttpContext.Session.Remove(key);
        }

        public async Task ClearAsync()
        {
            ClearAsync(_storageType);
        }
        // Clear all items from browser storage
        public async Task ClearAsync(string storageType)
        {
            if (storageType != "localStorage" &&
                storageType != "sessionStorage" &&
                storageType != "HttpContext")
                throw new ArgumentException("Invalid storage type. Use 'localStorage' or 'sessionStorage'.");
            if (storageType == "localStorage" ||
                storageType == "sessionStorage")
                await _jsRuntime.InvokeVoidAsync($"{storageType}.clear");
            else
                _httpContextAccessor.HttpContext.Session.Clear();
        }
    }
}








