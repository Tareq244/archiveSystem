namespace archiveSystem.Models.dataBase
{
    public class RolePermissions
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }

        // Navigation properties
        public Role Role { get; set; }
        public Permissions Permission { get; set; }
    }
}
