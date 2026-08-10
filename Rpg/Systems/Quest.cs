namespace RpgGame.Systems;

/// <summary>
/// Missões simples: falar com NPC, derrotar inimigos, recompensas.
/// </summary>
public class Quest
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int TargetKills { get; set; }
    public int CurrentKills { get; set; }
    public bool TalkedToNpc { get; set; }
    public bool Completed { get; set; }
    public int RewardXp { get; set; }
    public string? RewardItem { get; set; }

    public void RegisterKill()
    {
        if (Completed) return;
        CurrentKills++;
        CheckComplete();
    }

    public void TalkToNpc()
    {
        TalkedToNpc = true;
        CheckComplete();
    }

    private void CheckComplete()
    {
        if (TalkedToNpc && CurrentKills >= TargetKills)
        {
            Completed = true;
        }
    }
}