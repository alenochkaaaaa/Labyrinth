using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AssembleMain
{
    [MenuItem("Labyrinth/Assemble Main Scene")]
    public static void Assemble()
    {
        // 1. Удаляем старый Floor (только в корне сцены)
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go.name == "Floor" && go.transform.parent == null)
                Object.DestroyImmediate(go);
        }

        // 2. Удаляем старый Level, если он уже есть
        GameObject oldLevel = GameObject.Find("Level");
        if (oldLevel != null) Object.DestroyImmediate(oldLevel);

        // 3. Вставляем Level.prefab
        GameObject levelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level.prefab");
        if (levelPrefab == null) { Debug.LogError("Level.prefab не найден"); return; }
        GameObject level = (GameObject)PrefabUtility.InstantiatePrefab(levelPrefab);
        level.transform.position = Vector3.zero;

        // 4. Шарик на старт
        GameObject ball = GameObject.FindWithTag("Player");
        Transform start = level.transform.Find("StartPoint");
        if (ball != null && start != null)
        {
            ball.transform.position = start.position;
            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb != null) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
        }

        // 5. Trap: подставляем StartPoint, DoorButton: дверь (если не заполнено)
        foreach (var trap in level.GetComponentsInChildren<Trap>(true))
            if (trap.startPoint == null && start != null) trap.startPoint = start;
        Transform door = level.transform.Find("Door");
        foreach (var btn in level.GetComponentsInChildren<DoorButton>(true))
            if (btn.door == null && door != null) btn.door = door.gameObject;

        // 6. Камера сверху над всем уровнем
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 22, 0);
            cam.transform.rotation = Quaternion.Euler(90, 0, 0);
        }

        // 7. UI и GameManager, если их нет
        if (Object.FindFirstObjectByType<UIController>() == null)
        {
            var ui = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI.prefab");
            if (ui != null) PrefabUtility.InstantiatePrefab(ui);
        }
        if (Object.FindFirstObjectByType<GameManager>() == null)
        {
            var gm = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameManager.prefab");
            if (gm != null) PrefabUtility.InstantiatePrefab(gm);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Labyrinth: главная сцена собрана. Нажми Play.");
    }
}
