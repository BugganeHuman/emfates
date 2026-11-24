namespace emfates.Models;

public enum CountryStatus
{
    Null = 0,
    No = 1,
    Maybe = 2,
    Yes = 3
}

public record CountryLinkDto(int Id, string Name, string Link);

public class Country
{
    public int Id { get; set; }
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("dd.MM.yyyy H:m:ss");
    public string Name { get; set; } = "";
    public string Pros { get; set; } = "";
    public string Cons { get; set; } = "";
    public string Note { get; set; } = "";
    public CountryStatus CountryStatus { get; set; } = CountryStatus.Null;
    public User User { get; set; } = null!;
    public string UserId { get; set; } = "";
}
