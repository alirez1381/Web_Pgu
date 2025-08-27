public class UsersVM
{
    public string id {  get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string email { get; set; }
    public List<string> Roles { get; set; } = new();
    public bool IsLocked { get; set; }

}