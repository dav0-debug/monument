public static class SpawnRequest
{
    public static string PrefabName { get; set; }

    /// <summary> Вызвать из кнопки, чтобы запросить спавн префаба после загрузки сцены </summary>
    public static void RequestSpawn(string prefabName)
    {
        PrefabName = prefabName;
    }

    /// <summary> Вызвать в целевой сцене, чтобы получить имя префаба и очистить запрос </summary>
    public static string ConsumeRequest()
    {
        string name = PrefabName;
        PrefabName = null;
        return name;
    }
}