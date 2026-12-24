using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    [CustomEditor(typeof(CollapsingArena))]
    public sealed class CollapsingArenaEditor : UnityEditor.Editor
    {
        bool painting;
        int tool;
        int selectedTile;
        int stroke = -1;
        int patternSeed = 1;
        Vector2Int? previousCell;

        void OnDisable() => FinishStroke();

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var arena = (CollapsingArena)target;
            using (new EditorGUI.DisabledScope(Application.isPlaying || !arena.originalFloor))
            {
                bool enabled = GUILayout.Toggle(painting, "Pintar en Scene", "Button");
                if (enabled != painting)
                {
                    painting = enabled;
                    FinishStroke();
                    SceneView.RepaintAll();
                }
                tool = GUILayout.Toolbar(tool, new[] { "Pintar", "Borrar" });
                string[] names = new string[(arena.tilePalette?.Length ?? 0) + 1];
                names[0] = "Base (mezcla orgánica)";
                for (int i = 1; i < names.Length; i++)
                    names[i] = arena.tilePalette[i - 1] ? arena.tilePalette[i - 1].name : "(Prefab vacío)";
                selectedTile = EditorGUILayout.Popup("Losa", Mathf.Clamp(selectedTile, 0, names.Length - 1), names);
                if (GUILayout.Button("Preparar lienzo"))
                    Prepare(arena);
                patternSeed = EditorGUILayout.IntField("Semilla del dibujo", patternSeed);
                if (GUILayout.Button("Repartir dibujos de las losas"))
                    TilePatternAuthoring.Dress(arena, patternSeed);
            }
            EditorGUILayout.HelpBox("Activa Pintar en Scene y usa clic izquierdo o arrastra. Mayús borra. " +
                "Alt permite mover la cámara. Ctrl+Z deshace una pincelada. Añade prefabs a Tile Palette para " +
                "ampliar la paleta. Guarda la escena para conservar el diseño.", MessageType.Info);
        }

        void OnSceneGUI()
        {
            var arena = (CollapsingArena)target;
            if (!painting || Application.isPlaying || !arena.originalFloor)
                return;

            arena.ConfigureGrid();
            Event input = Event.current;
            if (input.type == EventType.MouseUp || input.type == EventType.Ignore)
                FinishStroke();
            if (input.alt)
                return;
            if (input.type == EventType.Layout)
                HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

            Plane plane = new Plane(Vector3.up, arena.CellCenter(Vector2Int.zero));
            Ray ray = HandleUtility.GUIPointToWorldRay(input.mousePosition);
            if (!plane.Raycast(ray, out float distance))
                return;
            Vector2Int cell = arena.CellAt(ray.GetPoint(distance));
            Vector3 center = arena.CellCenter(cell);
            DrawGrid(arena, center);
            Handles.color = tool == 1 || input.shift ? Color.red : Color.green;
            Handles.DrawWireCube(center, new Vector3(arena.tileSize, .025f, arena.tileSize));
            HandleUtility.Repaint();

            if ((input.type != EventType.MouseDown && input.type != EventType.MouseDrag) || input.button != 0)
                return;
            if (stroke < 0)
            {
                Undo.IncrementCurrentGroup();
                stroke = Undo.GetCurrentGroup();
                Undo.SetCurrentGroupName("Paint arena tiles");
                Prepare(arena);
            }
            if (previousCell.HasValue)
                PaintLine(arena, previousCell.Value, cell, tool == 1 || input.shift);
            else
                PaintCell(arena, cell, tool == 1 || input.shift);
            previousCell = cell;
            EditorSceneManager.MarkSceneDirty(arena.gameObject.scene);
            input.Use();
        }

        void FinishStroke()
        {
            if (stroke >= 0)
                Undo.CollapseUndoOperations(stroke);
            stroke = -1;
            previousCell = null;
        }

        static void DrawGrid(CollapsingArena arena, Vector3 center)
        {
            const int radius = 12;
            float extent = radius * arena.tileSize;
            Vector3 origin = center - new Vector3(arena.tileSize, 0, arena.tileSize) * .5f;
            Handles.color = new Color(1, 1, 1, .18f);
            for (int i = -radius; i <= radius; i++)
            {
                float shift = i * arena.tileSize;
                Handles.DrawLine(origin + new Vector3(shift, 0, -extent), origin + new Vector3(shift, 0, extent));
                Handles.DrawLine(origin + new Vector3(-extent, 0, shift), origin + new Vector3(extent, 0, shift));
            }
        }

        void PaintLine(CollapsingArena arena, Vector2Int from, Vector2Int to, bool erase)
        {
            int steps = Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y));
            for (int i = 0; i <= steps; i++)
            {
                float progress = steps == 0 ? 0 : (float)i / steps;
                PaintCell(arena, new Vector2Int(Mathf.RoundToInt(Mathf.Lerp(from.x, to.x, progress)),
                    Mathf.RoundToInt(Mathf.Lerp(from.y, to.y, progress))), erase);
            }
        }

        void PaintCell(CollapsingArena arena, Vector2Int cell, bool erase)
        {
            ArenaTile existing = null;
            foreach (var tile in arena.tileRoot.GetComponentsInChildren<ArenaTile>(true))
            {
                if (arena.CellAt(tile.transform.position) == cell)
                {
                    existing = tile;
                    break;
                }
            }
            if (existing)
            {
                if (erase)
                    Undo.DestroyObjectImmediate(existing.gameObject);
                return;
            }
            if (erase)
                return;

            GameObject prefab = selectedTile > 0 && selectedTile <= arena.tilePalette.Length
                ? arena.tilePalette[selectedTile - 1] : TilePatternAuthoring.PrefabFor(arena, cell, patternSeed);
            if (!prefab || (selectedTile > 0 && (!PrefabUtility.IsPartOfPrefabAsset(prefab) ||
                !prefab.GetComponent<ArenaTile>() || !prefab.GetComponent<Collider>())))
            {
                Debug.LogWarning("La paleta necesita un prefab con ArenaTile y un Collider en la raíz.", arena);
                return;
            }
            var placed = (GameObject)PrefabUtility.InstantiatePrefab(prefab, arena.tileRoot);
            placed.transform.position = arena.CellCenter(cell) + Vector3.up * prefab.transform.position.y;
            if (selectedTile == 0) TilePatternAuthoring.Vary(placed.GetComponent<ArenaTile>(), cell, patternSeed);
            Undo.RegisterCreatedObjectUndo(placed, "Paint arena tile");
        }

        static void Prepare(CollapsingArena arena)
        {
            Undo.RecordObject(arena, "Prepare arena canvas");
            if (!arena.tileRoot)
            {
                var container = new GameObject("Tiles");
                Undo.RegisterCreatedObjectUndo(container, "Create tile container");
                container.transform.SetParent(arena.transform, false);
                arena.tileRoot = container.transform;
            }
            arena.ConfigureGrid();
            if (arena.floorDecorations)
            {
                Undo.RecordObject(arena.floorDecorations.gameObject, "Hide original floor");
                arena.floorDecorations.gameObject.SetActive(false);
            }
            EditorSceneManager.MarkSceneDirty(arena.gameObject.scene);
        }
    }
}

