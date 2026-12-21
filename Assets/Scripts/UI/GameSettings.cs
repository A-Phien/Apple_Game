using TMPro;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public AudioSource music, effects;
    public TMP_Text musicText, effectsText, screenText, status;

    void Start()
    {
        Apply(SaveManager.Load());
    }

    void Apply(SaveData data)
    {
        music.volume = data.musicVolume;
        effects.volume = data.sfxVolume;
        musicText.text = Mathf.RoundToInt(data.musicVolume * 100) + "%";
        effectsText.text = Mathf.RoundToInt(data.sfxVolume * 100) + "%";
        screenText.text = data.fullscreen ? "Bật" : "Tắt";
        if (!Application.isEditor && Screen.fullScreen != data.fullscreen)
            Screen.fullScreen = data.fullscreen;
    }

    bool Store(SaveData data)
    {
        if (SaveManager.Save(data))
        {
            Apply(data);
            status.text = "Đã lưu cài đặt";
            return true;
        }
        status.text = "Không lưu được cài đặt.";
        return false;
    }

    public void Music(int step)
    {
        SaveData data = SaveManager.Load();
        data.musicVolume = Mathf.Clamp01(data.musicVolume + step * .1f);
        Store(data);
    }

    public void Effects(int step)
    {
        SaveData data = SaveManager.Load();
        data.sfxVolume = Mathf.Clamp01(data.sfxVolume + step * .1f);
        Store(data);
    }

    public void Fullscreen()
    {
        SaveData data = SaveManager.Load();
        data.fullscreen = !data.fullscreen;
        if (Store(data) && Application.isEditor) status.text = "Toàn màn hình áp dụng trong bản Windows.";
    }

    public void Click()
    {
        effects.PlayOneShot(effects.clip);
    }
}
