using UnityEngine;

public class XPManager : MonoBehaviour
{
    public int Level { get; private set; } = 1;
    public int XP { get; private set; }
    public int RequiredXP => 100 + (Level - 1) * 50;
    public int PendingChoices { get; private set; }

    public void AddXP(int amount)
    {
        XP += amount;

        // Trừ ngưỡng cũ trước khi tăng cấp để giữ lại XP dư.
        while (XP >= RequiredXP)
        {
            XP -= RequiredXP;
            Level++;
            PendingChoices++;
        }
    }

    public void FinishChoice()
    {
        if (PendingChoices > 0) PendingChoices--;
    }

#if UNITY_EDITOR
    [ContextMenu("Test Level Up")]
    void TestLevelUp()
    {
        if (Application.isPlaying && Time.timeScale > 0) AddXP(RequiredXP - XP);
    }
#endif
}
