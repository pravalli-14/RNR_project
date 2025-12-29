namespace RewardsAndRecognitionWebAPI.ViewModels
{
    public class UserView
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;

        public string? TeamName { get; set; }        // "Not Assigned" if null
        public string? ManagerName { get; set; }     // "No Manager" if null
        public string? Role { get; set; }            // "No Role" if null

        public bool IsDeleted { get; set; }
    }
}
