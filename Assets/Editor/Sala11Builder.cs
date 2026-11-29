using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Ferramenta de editor (não entra no jogo): monta a sala 1.1 na cena aberta,
// seguindo a planta combinada (36 x 23 tiles com origem em 0,0 e a rua embaixo).
// Menu: Tools > BACKSEAT > Montar sala 1.1  e  Tools > BACKSEAT > Colocar inimigos
public static class Sala11Builder
{
    const string FloorTilePath = "Assets/Art/Titles/tile_floor_0.asset";
    const string WallTilePath = "Assets/Art/Titles/tile_wall_0.asset";
    const string WallSpritePath = "Assets/Art/Titles/tile_wall.png";
    const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";
    const string EnemyPrefabPath = "Assets/Prefabs/Enemy/Enemy.prefab";

    // Planta. A primeira linha é y = 22 (topo da sala); a última é y = -4 (fundo da rua).
    // '#' parede, '.' chão, 'D' porta (chão, fechada pelo ExitBlock), ' ' nada.
    static readonly string[] Map =
    {
        "####################################", // 22
        "#..........................#.......#", // 21
        "#..........................#.......#", // 20
        "#..........................#.......#", // 19
        "#.......###############.......##...#", // 18
        "#..................................#", // 17
        "#..........................#.......#", // 16
        "####...##..................#.......#", // 15
        "#..........................####..###", // 14
        "#.......##....##....##.............#", // 13
        "#.......##....##....##.............#", // 12
        "#.....#....................##......#", // 11
        "#.....#....................##......#", // 10
        "#..........................##......#", // 9
        "#........##....##....##.......##...#", // 8
        "#........##....##....##............#", // 7
        "###..##............................#", // 6
        "#.....#..................##........#", // 5
        "#........................##........#", // 4
        "#..................................#", // 3
        "#.....#.....#######................#", // 2
        "#............................####..#", // 1
        "##DD################################", // 0
        "#............#                      ", // -1
        "#............#                      ", // -2
        "#............#                      ", // -3
        "##############                      ", // -4
    };

    // Inimigos: posição inicial e os dois pontos de patrulha (iguais à tabela da planta)
    static readonly Vector2[,] EnemyPoints =
    {
        { new Vector2(3.5f, 20.5f),  new Vector2(13.5f, 20.5f) },
        { new Vector2(29.5f, 20.5f), new Vector2(33.5f, 20.5f) },
        { new Vector2(15.5f, 10.5f), new Vector2(25.5f, 10.5f) },
        { new Vector2(29.5f, 5.5f),  new Vector2(32.5f, 5.5f) },
        { new Vector2(4.5f, 12.5f),  new Vector2(4.5f, 10.5f) },
    };

    static readonly Vector3 SpawnPosition = new Vector3(3.5f, 2.5f, 0f);

    [MenuItem("Tools/BACKSEAT/Montar sala 1.1")]
    public static void Build()
    {
        if (GameObject.Find("Grid") != null || GameObject.Find("Room_1_1") != null)
        {
            EditorUtility.DisplayDialog("Montar sala 1.1",
                "A cena já tem um Grid ou um Room_1_1. Apague os dois antes de montar de novo.", "OK");
            return;
        }

        TileBase floorTile = AssetDatabase.LoadAssetAtPath<TileBase>(FloorTilePath);
        TileBase wallTile = AssetDatabase.LoadAssetAtPath<TileBase>(WallTilePath);
        Sprite wallSprite = LoadSprite(WallSpritePath);
        if (floorTile == null || wallTile == null)
        {
            EditorUtility.DisplayDialog("Montar sala 1.1", "Não achei os tiles em Assets/Art/Titles.", "OK");
            return;
        }

        int wallsLayer = LayerMask.NameToLayer(Names.WallsLayer);

        // Grid com os dois Tilemaps
        GameObject grid = new GameObject("Grid", typeof(Grid));
        Undo.RegisterCreatedObjectUndo(grid, "Montar sala 1.1");

        Tilemap floor = CreateTilemap("Floor", grid.transform, -10);
        Tilemap walls = CreateTilemap("Walls", grid.transform, 0);
        walls.gameObject.layer = wallsLayer;

        // Pinta a planta
        for (int row = 0; row < Map.Length; row++)
        {
            int y = 22 - row;
            string line = Map[row];
            for (int x = 0; x < line.Length; x++)
            {
                char c = line[x];
                if (c == ' ') continue;
                Vector3Int cell = new Vector3Int(x, y, 0);
                floor.SetTile(cell, floorTile);
                if (c == '#') walls.SetTile(cell, wallTile);
            }
        }

        // Colisão das paredes: um colisor só, sem emendas
        Rigidbody2D wallsBody = walls.gameObject.AddComponent<Rigidbody2D>();
        wallsBody.bodyType = RigidbodyType2D.Static;
        TilemapCollider2D tilemapCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
        tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
        CompositeCollider2D composite = walls.gameObject.AddComponent<CompositeCollider2D>();
        composite.geometryType = CompositeCollider2D.GeometryType.Polygons;

        // Objeto da sala
        GameObject room = new GameObject("Room_1_1");
        Undo.RegisterCreatedObjectUndo(room, "Montar sala 1.1");

        GameObject spawn = new GameObject("SpawnPoint");
        spawn.transform.SetParent(room.transform);
        spawn.transform.position = SpawnPosition;

        GameObject exitBlock = new GameObject("ExitBlock");
        exitBlock.transform.SetParent(room.transform);
        exitBlock.transform.position = new Vector3(3f, 0.5f, 0f);
        exitBlock.transform.localScale = new Vector3(2f, 1f, 1f);
        exitBlock.layer = wallsLayer;
        SpriteRenderer exitRenderer = exitBlock.AddComponent<SpriteRenderer>();
        exitRenderer.sprite = wallSprite;
        exitBlock.AddComponent<BoxCollider2D>().size = Vector2.one;

        GameObject enemies = new GameObject("Enemies");
        enemies.transform.SetParent(room.transform);
        GameObject points = new GameObject("PatrolPoints");
        points.transform.SetParent(room.transform);

        for (int i = 0; i < 5; i++)
        {
            for (int p = 0; p < 2; p++)
            {
                GameObject point = new GameObject("E" + (i + 1) + "_P" + p);
                point.transform.SetParent(points.transform);
                point.transform.position = EnemyPoints[i, p];
            }
        }

        // Limite da câmera: cobre a sala e a rua (36 x 27, de y = -4 a y = 23)
        GameObject bounds = new GameObject("CameraBounds");
        Undo.RegisterCreatedObjectUndo(bounds, "Montar sala 1.1");
        bounds.layer = LayerMask.NameToLayer("Ignore Raycast");
        bounds.transform.position = new Vector3(18f, 9.5f, 0f);
        BoxCollider2D boundsCollider = bounds.AddComponent<BoxCollider2D>();
        boundsCollider.isTrigger = true;
        boundsCollider.size = new Vector2(36f, 27f);

        // Jogador no spawn: reaproveita o que já estiver na cena, senão cria pelo prefab
        GameObject player = GameObject.FindWithTag(Names.PlayerTag);
        if (player == null)
        {
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            if (playerPrefab != null)
            {
                player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
                Undo.RegisterCreatedObjectUndo(player, "Montar sala 1.1");
            }
        }
        if (player != null)
        {
            Undo.RecordObject(player.transform, "Montar sala 1.1");
            player.transform.position = SpawnPosition;
        }

        PlaceEnemies();

        EditorSceneManager.MarkSceneDirty(grid.scene);
        Debug.Log("Sala 1.1 montada. Confira e salve a cena (Ctrl+S).");
    }

    // Coloca os 5 inimigos do prefab do Lipe e liga os pontos de patrulha.
    // Pode ser rodado de novo depois do merge do prefab Enemy.
    [MenuItem("Tools/BACKSEAT/Colocar inimigos")]
    public static void PlaceEnemies()
    {
        GameObject room = GameObject.Find("Room_1_1");
        Transform enemies = room != null ? room.transform.Find("Enemies") : null;
        Transform points = room != null ? room.transform.Find("PatrolPoints") : null;
        if (enemies == null || points == null)
        {
            Debug.LogWarning("Monte a sala antes de colocar os inimigos.");
            return;
        }

        GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Prefab Enemy ainda não existe (falta o merge do PR #11). " +
                             "Depois do merge, use Tools > BACKSEAT > Colocar inimigos.");
            return;
        }

        if (enemies.childCount > 0)
        {
            Debug.LogWarning("Room_1_1/Enemies já tem inimigos. Apague-os antes de colocar de novo.");
            return;
        }

        for (int i = 0; i < 5; i++)
        {
            GameObject enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab, enemies);
            Undo.RegisterCreatedObjectUndo(enemy, "Colocar inimigos");
            enemy.name = "Enemy_" + (i + 1);
            enemy.transform.position = EnemyPoints[i, 0];

            Component controller = enemy.GetComponent("EnemyController");
            if (controller == null) continue;

            SerializedObject so = new SerializedObject(controller);
            SerializedProperty list = so.FindProperty("patrolPoints");
            if (list == null) continue;
            list.arraySize = 2;
            list.GetArrayElementAtIndex(0).objectReferenceValue = points.Find("E" + (i + 1) + "_P0");
            list.GetArrayElementAtIndex(1).objectReferenceValue = points.Find("E" + (i + 1) + "_P1");
            so.ApplyModifiedProperties();
        }

        EditorSceneManager.MarkSceneDirty(room.scene);
        Debug.Log("5 inimigos colocados com os pontos de patrulha. Salve a cena (Ctrl+S).");
    }

    static Tilemap CreateTilemap(string name, Transform parent, int order)
    {
        GameObject go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(parent);
        go.GetComponent<TilemapRenderer>().sortingOrder = order;
        return go.GetComponent<Tilemap>();
    }

    static Sprite LoadSprite(string path)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite) return sprite;
        }
        return null;
    }
}
