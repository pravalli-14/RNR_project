using Microsoft.AspNetCore.Components;
using RewardsAndRecognitionBlazorApp.ViewModels;
using System.Net.Http.Json;

namespace RewardsAndRecognitionBlazorApp.Pages.User
{
    public partial class Create
    {
        // If you call like: /users/create?returnUrl=/users
        [SupplyParameterFromQuery(Name = "returnUrl")]
        public string? ReturnUrl { get; set; }

        private string CancelUrl => string.IsNullOrWhiteSpace(ReturnUrl) ? "/users" : ReturnUrl!;

        // ---- Model for Create screen (do NOT send PasswordHash from UI; UI sends Password, API hashes it)
        private CreateUserView Model { get; set; } = new();

        // Dropdown data
        private List<string> Roles { get; set; } = new();
        private List<TeamView> Teams { get; set; } = new();

        // UI state
        private bool IsSubmitting { get; set; }
        private string? ErrorMessage { get; set; }

        // Password toggle
        private bool _showPassword;
        private string PasswordInputType => _showPassword ? "text" : "password";
        private string EyeIcon => _showPassword ? "fa-eye-slash" : "fa-eye";

        // Same logic as MVC: only Employee can select Team
        private bool TeamDisabled => !string.Equals(Model.SelectedRole, "Employee", StringComparison.OrdinalIgnoreCase);

        protected override async Task OnInitializedAsync()
        {
            // Change these endpoints to match your WebAPI routes.
            // Expected: roles -> List<string>, teams -> List<TeamView>
            Roles = await Http.GetFromJsonAsync<List<string>>("api/roles") ?? new();
            Teams = await Http.GetFromJsonAsync<List<TeamView>>("api/team") ?? new();

            // Ensure Team disabled/enabled is correct on first load
            if (TeamDisabled)
                Model.TeamId = null;
        }

        private void TogglePassword() => _showPassword = !_showPassword;

        private void OnRoleChanged(ChangeEventArgs _)
        {
            if (TeamDisabled)
                Model.TeamId = null;
        }

        private async Task CreateUser()
        {
            ErrorMessage = null;
            IsSubmitting = true;

            try
            {
                // POST create user - API should accept CreateUserDto and hash password internally
                var resp = await Http.PostAsJsonAsync("api/User/register", Model);

                if (!resp.IsSuccessStatusCode)
                {
                    ErrorMessage = await resp.Content.ReadAsStringAsync();
                    return;
                }

                Nav.NavigateTo(CancelUrl);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsSubmitting = false;
            }
        }
    }
}
