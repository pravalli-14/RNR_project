using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace RewardsAndRecognitionBlazorApp.Pages.Account
{
    public partial class LogOut : ComponentBase
    {
        private bool isProcessing;
        private bool hasLoggedOut;

        [Inject] private HttpClient Http { get; set; }
        [Inject] private NavigationManager Navigation { get; set; }
        [Inject] private ILogger<LogOut> Logger { get; set; }

        private async Task OnLogoutClicked()
        {
            isProcessing = true;

            try
            {
                // Calls your WebAPI: AccountController.Logout
                // POST api/account/logout
                var response = await Http.PostAsync("api/account/logout", content: null);

                if (response.IsSuccessStatusCode)
                {
                    Logger.LogInformation("User logged out via API.");
                    hasLoggedOut = true;

                    // If you prefer immediate redirect instead of showing a message:
                    // Navigation.NavigateTo("/login", forceLoad: true);
                }
                else
                {
                    var body = await response.Content.ReadAsStringAsync();
                    Logger.LogWarning("Logout failed: {Status} - {Body}", response.StatusCode, body);
                    // Still mark as logged out from client perspective
                    hasLoggedOut = true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error during logout call to API.");
                // You could show an error message here if you add a field for it
                hasLoggedOut = true;
            }
            finally
            {
                isProcessing = false;
                StateHasChanged();
            }
        }

        private void GoHome()
        {
            Navigation.NavigateTo("/", forceLoad: true);
        }
    }
}

