public class UserService
{
    private readonly List<User> userList = new List<User>();

    public void AddUser(User user)
    {
        userList.Add(user);
    }

    public List<User> GetAllUsers()
    {
        return userList;
    }

    public User? FindUser(Guid id)
    {
        return userList.FirstOrDefault(u => u.Id == id);
    }
}