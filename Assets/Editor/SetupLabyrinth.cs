using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupLabyrinth
{
    [MenuItem("Labyrinth/Setup Scene")]
    public static void Setup()
    {
        // Удаляем старые Ball и Floor, чтобы собрать заново правильно
        foreach (string n in new[] { "Ball", "Floor" })
        {
            GameObject old;
            while ((old = GameObject.Find(n)) != null)
                Object.DestroyImmediate(old);
        }

        // Пол: Plane с коллайдером
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(2, 1, 2);

        // Шарик: Sphere + коллайдер + Rigidbody + скрипт + тег Player
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Ball";
        ball.transform.position = new Vector3(0, 0.5f, 0);
        ball.tag = "Player";
        Rigidbody rb = ball.AddComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;
        ball.AddComponent<BallController>();

        // Цвета
        Material ballMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/BallMat.mat");
        Material floorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/FloorMat.mat");
        if (ballMat != null) ball.GetComponent<Renderer>().sharedMaterial = ballMat;
        if (floorMat != null) floor.GetComponent<Renderer>().sharedMaterial = floorMat;

        // Камера сверху
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 10, -8);
            cam.transform.rotation = Quaternion.Euler(50, 0, 0);
        }

        // GameManager в сцене (если ещё нет)
        if (Object.FindFirstObjectByType<GameManager>() == null)
        {
            GameObject gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameManager.prefab");
            if (gmPrefab != null) PrefabUtility.InstantiatePrefab(gmPrefab);
        }

        // Ball.prefab
        System.IO.Directory.CreateDirectory("Assets/Prefabs");
        PrefabUtility.SaveAsPrefabAssetAndConnect(ball, "Assets/Prefabs/Ball.prefab", InteractionMode.AutomatedAction);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Labyrinth: сцена собрана. Нажми Play.");
    }
}
