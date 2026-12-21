namespace BugRoom.Services;

public class RankService
{
    public string GetRank(int totalXp)
    {
        return totalXp switch
        {
            < 0 => throw new ArgumentOutOfRangeException(nameof(totalXp)),
            < 50 => "Стажёр «У меня работает»",
            < 150 => "Следопыт по логам",
            < 300 => "Гроза багов",
            < 500 => "Пожарный продакшена",
            _ => "Легенда «У всех работает»"
        };
    }
}