namespace BugRoom.Models;

public class Profile
{
    public int Id { get; private set; }

    public string Name { get; private set; } = "";

    public string Avatar { get; private set; } = "";

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Profile(string name, string avatar)
    {
        Update(name, avatar);
    }

    public void Update(string name, string avatar)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя профиля не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(avatar))
        {
            throw new ArgumentException("Необходимо выбрать аватар.");
        }

        Name = name.Trim();
        Avatar = avatar.Trim();
    }
}