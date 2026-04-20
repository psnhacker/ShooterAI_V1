using System.Text;

public class AIProfiler
{
    public float CombatScore;
    public float CoverScore;
    public float ReloadScore;
    public float SearchScore;

    public string CurrentState;

    StringBuilder sb = new StringBuilder();

    public void RecordScores(float combat, float cover, float reload, float search)
    {
        CombatScore = combat;
        CoverScore = cover;
        ReloadScore = reload;
        SearchScore = search;
    }

    public void SetState(string state)
    {
        CurrentState = state;
    }

    public string GetDebugText()
    {
        sb.Clear();
        sb.AppendLine("=== AI ===");
        sb.AppendLine($"State: {CurrentState}");
        sb.AppendLine($"Combat: {CombatScore:F2}");
        sb.AppendLine($"Cover: {CoverScore:F2}");
        sb.AppendLine($"Reload: {ReloadScore:F2}");
        sb.AppendLine($"Search: {SearchScore:F2}");
        return sb.ToString();
    }
}