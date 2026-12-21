using System;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "orchard.json");
    static bool readOnly;

    static SaveData Read(string path)
    {
        string json = File.ReadAllText(path);
        if (!json.Contains("\"schemaVersion\"")) throw new InvalidDataException("Thiếu phiên bản");
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        if (data.schemaVersion != 1) throw new InvalidDataException("Phiên bản chưa hỗ trợ");
        data.Validate();
        return data;
    }

    public static SaveData Load()
    {
        readOnly = false;
        string path = FilePath;
        try
        {
            if (File.Exists(path)) return Read(path);
            if (File.Exists(path + ".bak")) return Read(path + ".bak");
        }
        catch (Exception error)
        {
            Debug.LogWarning("Lỗi đọc dữ liệu: " + error.Message);
            try
            {
                // Giữ nguyên bản lỗi để có thể khôi phục sau.
                if (File.Exists(path))
                    File.Move(path, path + ".invalid-" + DateTime.UtcNow.Ticks);
                if (File.Exists(path + ".bak")) return Read(path + ".bak");
            }
            catch (Exception backupError)
            {
                readOnly = true;
                Debug.LogWarning("Không đọc được bản sao: " + backupError.Message);
            }
        }

        var data = new SaveData();
        data.Validate();
        return data;
    }

    public static bool Save(SaveData data)
    {
        if (readOnly) return false;
        string path = FilePath;
        string temp = path + ".tmp";
        try
        {
            data.Validate();
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
            else File.Move(temp, path);
            return true;
        }
        catch (Exception error)
        {
            Debug.LogWarning("Không lưu được dữ liệu: " + error.Message);
            return false;
        }
    }

    public static int Reward(int score, int bosses, bool victory)
    {
        int coins = score / 100 + bosses * 20;
        if (victory) coins += 50;
        return coins;
    }

    public static bool FinishRun(string runId, int score, int level, int bosses, bool victory)
    {
        SaveData data = Load();
        if (data.lastCommittedRunId == runId) return true;

        data.coins += Reward(score, bosses, victory);
        data.bestScore = Mathf.Max(score, data.bestScore);
        data.bestLevel = Mathf.Max(level, data.bestLevel);
        data.totalBossesDefeated += bosses;
        if (victory) data.totalVictories++;
        data.lastCommittedRunId = runId;
        return Save(data);
    }
}
