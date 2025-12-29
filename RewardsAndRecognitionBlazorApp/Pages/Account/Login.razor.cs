//using Microsoft.AspNetCore.Components;
//using Microsoft.Extensions.Logging;
//using System.ComponentModel.DataAnnotations;
//using static RewardsAndRecognitionBlazorApp.Pages.Login;
//using System;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Components.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.Extensions.Logging;
////using RewardsAndRecognitionRepository.Models;

//namespace RewardsAndRecognitionBlazorApp.Pages
//{
//    public partial class Login : ComponentBase
//    {


//        private LoginModel loginModel = new();
//    private bool isSubmitting = false;
//    private string errorMessage;
//    private bool showPassword = false;

//    private string passwordInputType => showPassword ? "text" : "password";
//    private string passwordToggleIcon => showPassword ? "fa-eye-slash" : "fa-eye";

//    [Inject] private SignInManager<User> SignInManager { get; set; }
//    [Inject] private NavigationManager Navigation { get; set; }
//    [Inject] private ILogger<Login> Logger { get; set; }

//    // To check if user is already logged in
//    [CascadingParameter] private Task<AuthenticationState> AuthenticationStateTask { get; set; }

//    protected override async Task OnInitializedAsync()
//    {
//        // Equivalent to your OnGetAsync check
//        var authState = await AuthenticationStateTask;
//        var user = authState.User;

//        if (user?.Identity != null && user.Identity.IsAuthenticated)
//        {
//            // Redirect to home if user is already logged in
//            Navigation.NavigateTo("/", true);
//            return;
//        }

//        // (If you use external providers and need to clear external cookies,
//        // that would be handled server-side similar to HttpContext.SignOutAsync)
//    }

//    private async Task HandleLogin()
//    {
//        isSubmitting = true;
//        errorMessage = null;

//        try
//        {
//            // Same as _signInManager.PasswordSignInAsync in your cshtml.cs
//            var result = await SignInManager.PasswordSignInAsync(
//                loginModel.Email,
//                loginModel.Password,
//                loginModel.RememberMe,
//                lockoutOnFailure: false);

//            if (result.Succeeded)
//            {
//                Logger.LogInformation("User logged in.");
//                // You can support returnUrl via query string if you want.
//                Navigation.NavigateTo("/", true);
//                return;
//            }

//            if (result.RequiresTwoFactor)
//            {
//                // Match your MVC redirect to LoginWith2fa page
//                // Adjust route as per your app
//                Navigation.NavigateTo($"/loginwith2fa?rememberMe={loginModel.RememberMe}", true);
//                return;
//            }

//            if (result.IsLockedOut)
//            {
//                Logger.LogWarning("User account locked out.");
//                Navigation.NavigateTo("/lockout", true);
//                return;
//            }

//            // Invalid login
//            errorMessage = "Invalid login attempt.";
//        }
//        catch (Exception ex)
//        {
//            Logger.LogError(ex, "An error occurred during login.");
//            errorMessage = "An error occurred during login.";
//        }
//        finally
//        {
//            isSubmitting = false;
//        }
//    }

//    private void TogglePasswordVisibility()
//    {
//        showPassword = !showPassword;
//    }

//    public class LoginModel
//    {
//        [Required]
//        [EmailAddress]
//        public string Email { get; set; }

//        [Required]
//        [DataType(DataType.Password)]
//        public string Password { get; set; }

//        [Display(Name = "Remember me?")]
//        public bool RememberMe { get; set; }
//    }

//}
//}
using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace RewardsAndRecognitionBlazorApp.Pages.Account
{
    public partial class Login : ComponentBase
    {
        private LoginModel loginModel = new();
        private bool isSubmitting;
        private string errorMessage;
        private bool showPassword;

        private string passwordInputType => showPassword ? "text" : "password";
        private string passwordToggleIcon => showPassword ? "fa-eye-slash" : "fa-eye";

        //[Inject] private HttpClient Http { get; set; }
        //[Inject] private NavigationManager Navigation { get; set; }
        [Inject] private ILogger<Login> Logger { get; set; }

        protected override Task OnInitializedAsync()
        {
            // Optional: if you have an auth state provider that can tell you if already logged in,
            // you can redirect to "/" here.
            return Task.CompletedTask;
        }

        private async Task HandleLogin()
        {
            isSubmitting = true;
            errorMessage = null;

            try
            {
                // This calls your RewardsAndRecognitionWebAPI
                // Make sure Http.BaseAddress is set to your API URL in Program.cs
                // e.g. builder.Services.AddHttpClient(...)

                var response = await Http.PostAsJsonAsync("api/account/login", loginModel);

                if (response.IsSuccessStatusCode)
                {
                    // If your API uses cookies, they will be set on the HTTP response (same-origin).
                    // If using JWT, typically the API returns a token here that you should store.
                    Logger.LogInformation("User logged in via API.");
                    Navigation.NavigateTo("/", true);
                    return;
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    errorMessage = "Invalid login attempt.";
                }
                else if (response.StatusCode == HttpStatusCode.Locked) // if you map lockout to 423 or similar
                {
                    errorMessage = "User account is locked out.";
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Logger.LogWarning("Login failed. Status: {Status}, Response: {Content}", response.StatusCode, content);
                    errorMessage = "Login failed. Please try again.";
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error during login call to API.");
                errorMessage = "An error occurred during login.";
            }
            finally
            {
                isSubmitting = false;
            }
        }

        private void TogglePasswordVisibility()
        {
            showPassword = !showPassword;
        }

        public class LoginModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }
    }
}
