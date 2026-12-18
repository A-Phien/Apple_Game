using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SpringMapCheck
{
    const float HalfWidth = 80f / 9f;

    static SpringMapCheck()
    {
        SceneView.duringSceneGui += DrawMarkers;
    }

    static void DrawMarkers(SceneView view)
    {
        if (!view.drawGizmos || Event.current.type != EventType.Repaint) return;
        var world = GameObject.Find("EnvironmentRoot");
        if (!world) return;
        var trees = world.transform.Find("OrchardTrees");
        if (!trees) return;
        using (new Handles.DrawingScope(Color.cyan))
        {
            foreach (Transform tree in trees)
            {
                var points = tree.Find("SpawnPoints");
                if (!points) continue;
                foreach (Transform point in points)
                    Handles.DrawWireDisc(point.position, Vector3.forward, .12f);
            }
            foreach (var marker in new[] { "Ground", "DespawnZone" })
            {
                var line = world.transform.Find(marker);
                if (line) Handles.DrawLine(line.position + Vector3.left * HalfWidth,
                                          line.position + Vector3.right * HalfWidth);
            }
        }
    }

    static void Require(bool valid, string message)
    {
        if (!valid) throw new System.InvalidOperationException(message);
    }

    [MenuItem("Apple Harvest/Validate Spring Map")]
    public static void Validate()
    {
        var world = GameObject.Find("EnvironmentRoot");
        var player = GameObject.Find("Player");
        Require(world && player, "Open Gameplay.unity first.");
        var camera = Camera.main;
        Require(camera && camera.orthographic && Mathf.Approximately(camera.orthographicSize, 5)
                && camera.transform.position == new Vector3(0, 0, -10), "Check camera.");
        var trees = world.transform.Find("OrchardTrees");
        Require(trees && trees.childCount == 3, "Expected three trees.");
        int index = 0;
        foreach (Transform tree in trees)
        {
            Require(PrefabUtility.IsPartOfPrefabInstance(tree)
                    && Mathf.Approximately(tree.position.x, 5 * (index++ - 1)), "Check tree instance.");
            var points = tree.Find("SpawnPoints");
            Require(points && points.childCount == 3, "Expected three points per tree.");
            foreach (Transform point in points)
            {
                var p = point.position;
                Require(Mathf.Abs(p.x) <= 7.5f && p.y >= 2.5f && p.y <= 3.5f, "Invalid spawn " + p);
            }
        }
        var root = world.transform;
        var light = Object.FindFirstObjectByType<UnityEngine.Rendering.Universal.Light2D>();
        Require(light, "Missing Global Light 2D.");
        var layers = new SerializedObject(light).FindProperty("m_ApplyToSortingLayers");
        var lit = new System.Collections.Generic.HashSet<int>();
        for (int i = 0; i < layers.arraySize; i++)
            lit.Add(layers.GetArrayElementAtIndex(i).intValue);
        Require(Mathf.Approximately(root.Find("Ground").position.y, -3.8f)
                && Mathf.Approximately(root.Find("DespawnZone").position.y, -4.3f)
                && Mathf.Approximately(root.Find("Boundaries/Left").position.x, -HalfWidth)
                && Mathf.Approximately(root.Find("Boundaries/Right").position.x, HalfWidth), "Check map limits.");
        Require(PrefabUtility.IsPartOfPrefabInstance(player) && player.transform.Find("Basket/BasketSprite")
                && Mathf.Approximately(player.transform.position.y, -3.8f), "Check Player.");
        foreach (var obj in world.scene.GetRootGameObjects())
        {
            foreach (var t in obj.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0, t.name);
            foreach (var sr in obj.GetComponentsInChildren<SpriteRenderer>(true))
            {
                Require(sr.sprite && sr.sortingLayerID != 0, "Sprite or layer missing on " + sr.name);
                Require(lit.Contains(sr.sortingLayerID), "Unlit layer on " + sr.name);
                if (sr.transform.IsChildOf(player.transform))
                    Require(sr.bounds.min.x >= -HalfWidth && sr.bounds.max.x <= HalfWidth, "Player clipped.");
            }
        }
        Debug.Log("Spring map PASS | 3 trees, 9 spawn points, player, boundaries and scene references");
    }
}
