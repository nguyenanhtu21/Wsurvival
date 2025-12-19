using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TreeSpawner))]
public class TreeSpawnerEditor : Editor
{
    private TreeSpawner spawner;
    private bool painting;

    private void OnEnable()
    {
        spawner = (TreeSpawner)target;
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(10);

        GUI.color = painting ? Color.red : Color.green;
        if (GUILayout.Button(painting ? "🛑 Stop Painting" : "🌲 Start Painting"))
        {
            painting = !painting;
            SceneView.RepaintAll();
        }
        GUI.color = Color.white;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!painting || spawner.treePrefab == null)
            return;

        Event e = Event.current;
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 500f, spawner.groundMask))
        {
            Handles.color = new Color(0, 1, 0, 0.2f);
            Handles.DrawSolidDisc(hit.point, hit.normal, spawner.brushRadius);

            // Click chuột trái để vẽ cây
            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
            {
                PaintTrees(hit.point);
                e.Use();
            }
        }

        SceneView.RepaintAll();
    }

    private void PaintTrees(Vector3 center)
    {
        Undo.IncrementCurrentGroup();
        for (int i = 0; i < spawner.density; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawner.brushRadius;
            Vector3 pos = center + new Vector3(randomCircle.x, 50f, randomCircle.y);

            if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 100f, spawner.groundMask))
            {
                Quaternion rot = Quaternion.Euler(0, Random.Range(0f, spawner.randomRotationY), 0);
                GameObject tree = (GameObject)PrefabUtility.InstantiatePrefab(spawner.treePrefab, spawner.transform);

                tree.transform.position = hit.point;
                tree.transform.rotation = rot;

                float scale = Random.Range(spawner.minScale, spawner.maxScale);
                tree.transform.localScale = Vector3.one * scale;

                Undo.RegisterCreatedObjectUndo(tree, "Spawn Tree");
            }
        }
    }
}
