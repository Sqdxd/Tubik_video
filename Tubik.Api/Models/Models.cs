namespace Tubik.Api.Models;

public class Database
{
    public List<User> Users { get; set; } = [];
    public List<Video> Videos { get; set; } = [];
}

public class User
{
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "user";
}

public class Credentials
{
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
}

public class ReactionInput
{
    public string Login { get; set; } = "";
    public bool Liked { get; set; }
    public bool Disliked { get; set; }
}

public class Video
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string FileName { get; set; } = "";
    public int Likes { get; set; }
    public int Dislikes { get; set; }
    public List<VideoReaction> Reactions { get; set; } = [];

    public string? Url => FileName.Length == 0 ? null : $"/videos/{FileName}";
}

public class VideoReaction
{
    public string Login { get; set; } = "";
    public string Type { get; set; } = "";
}
