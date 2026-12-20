using TMPro;
using UnityEngine;

public class SkillHUD : MonoBehaviour
{
    [SerializeField] PlayerSkills skills;
    [SerializeField] TMP_Text gravity;
    [SerializeField] TMP_Text slow;
    [SerializeField] LineRenderer ring;

    void LateUpdate()
    {
        ShowTimer(gravity, skills.GravityLeft, skills.QRemaining);
        ShowTimer(slow, skills.SlowLeft, skills.ERemaining);

        ring.enabled = skills.GravityLeft > 0;
        if (ring.enabled)
        {
            ring.transform.position = skills.Center;
            ring.transform.localScale = Vector3.one * skills.Radius;
        }
    }

    void ShowTimer(TMP_Text label, float active, float cooldown)
    {
        if (active > 0)
        {
            label.color = Color.cyan;
            if (cooldown > 0) label.SetText("Còn {0:1}s   Hồi {1:1}s", active, cooldown);
            else label.SetText("Còn {0:1}s   Sẵn sàng", active);
        }
        else if (cooldown > 0)
        {
            label.color = Color.white;
            label.SetText("Hồi {0:1}s", cooldown);
        }
        else
        {
            label.color = new Color(.6f, 1, .73f);
            label.text = "Sẵn sàng";
        }
    }
}
