using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static readonly string SaveFolderName = "GameWildSurvivalSaves";

    private static string GetSaveFolder()
    {
        string folder = Path.Combine(Application.persistentDataPath, SaveFolderName);

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        return folder;
    }

    private static string GetSlotPath(int slotIndex)
    {
        return Path.Combine(GetSaveFolder(), $"save_{slotIndex}.json");
    }

    public static void SaveGame(SaveData data, int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        File.WriteAllText(path, JsonUtility.ToJson(data, true));
    }

    public static SaveData LoadGame(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (!File.Exists(path)) return null;

        return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
    }

    public static void DeleteSave(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (File.Exists(path)) File.Delete(path);
    }

    public static bool SlotHasData(int slotIndex)
    {
        return File.Exists(GetSlotPath(slotIndex));
    }
}
