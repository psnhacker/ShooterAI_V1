using UnityEngine;

public class TauntStrategy
{
    float nextTauntTime;

    public void Tick(AIContext ctx)
    {
        if (Time.time < nextTauntTime) return;
        if (ctx.Player == null) return;

        if (Random.value < 0.01f)
        {
            Debug.Log("Taunt!");
            nextTauntTime = Time.time + Random.Range(5f, 10f);
        }
    }
}