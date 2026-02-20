namespace StudentManagement.Models
{
    public class TblUser
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;

        public string UserPassword { get; set; } = null!;
        public int? RoleId { get; set; }
        public bool IsActive { get; set; }

        public virtual Role? Role { get; set; }
    }
}
