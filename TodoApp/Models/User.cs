namespace TodoApp.Models
{
    public class User
    {
        public Guid Id { get; set; }

        public required string EmployeeId { get; set; }

        public string? Name { get; set; }

        public required string Password { get; set; }
    }
}
