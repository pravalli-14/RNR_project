using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using RewardsAndRecognitionBlazorApp.ViewModels;
using System.Net.Http.Json;

namespace RewardsAndRecognitionBlazorApp.Pages.User
{
    public partial class Index
    {
        private List<UserView> Users { get; set; } = new();
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        private bool IsBusy { get; set; }
        private string? Error { get; set; }
        private bool _showDeleted;
        private bool ShowDeleted
        {
            get => _showDeleted;
            set
            {
                if (_showDeleted == value) return;
                _showDeleted = value;
                //CurrentPage = 1;
                _ = LoadAsync(); // reload on toggle
            }
        }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("RNRWebAPI");
            //await GetAllUsers();
            await LoadAsync();

        }
        //private async Task GetAllUsers()
        //{
        //    try { 
        //        Users = await client.GetFromJsonAsync<List<UserView>>("api/User/");
        //    }
        //    catch(Exception ex)
        //    {

        //    }
        //}
        //=> await LoadAsync();

        private async Task LoadAsync()
        {
            try
            {
                IsBusy = true;
                Error = null;

                // Calls API controller endpoint: GET /api/users
                string url = ShowDeleted ? "api/user" : "api/user/active";
                Users = await client.GetFromJsonAsync<List<UserView>>(url) ?? new();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteAsync(string userId)
        {
            var confirmed = await JS.InvokeAsync<bool>("usersUi.confirmDelete");
            if (!confirmed) return;

            try
            {
                IsBusy = true;
                Error = null;

                // Calls API controller endpoint: DELETE /api/users/{id}
                var res = await Http.DeleteAsync($"api/User/{Uri.EscapeDataString(userId)}");
                res.EnsureSuccessStatusCode();

                await LoadAsync();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RestoreAsync(string userId)
        {
            try
            {
                IsBusy = true;
                Error = null;

                // Calls API controller endpoint: POST /api/users/{id}/restore
                var res = await Http.PostAsync($"api/User/{Uri.EscapeDataString(userId)}/restore", content: null);
                res.EnsureSuccessStatusCode();

                await LoadAsync();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
