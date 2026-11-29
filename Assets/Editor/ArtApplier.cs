using UnityEditor;
using UnityEngine;

// Ferramenta de editor (não entra no jogo): configura a importação dos sprites
// do jogo e troca os quadrados provisórios dos prefabs pelas artes.
// Menu: Tools > BACKSEAT > Aplicar artes
public static class ArtApplier
{
    const string SpriteFolder = "Assets/Art/Sprites/";

    [MenuItem("Tools/BACKSEAT/Aplicar artes")]
    public static void Apply()
    {
        // 1) Importação: 16 pixels por unidade, sem filtro, sem compressão
        string[] names = { "player", "player_dead", "enemy", "enemy_dead", "bat", "bat_outline", "car_topdown" };
        foreach (string n in names)
        {
            ConfigureSprite(SpriteFolder + n + ".png");
        }
        // Desenhos com bastão: 24 x 16, o corpo fica nos 16 px da esquerda (pivô no centro do corpo)
        ConfigureSprite(SpriteFolder + "player_bat.png", new Vector2(8f / 24f, 0.5f));
        ConfigureSprite(SpriteFolder + "enemy_bat.png", new Vector2(8f / 24f, 0.5f));

        // 2) Player: desenho vivo, corpo e sem a marca de frente (o desenho já mostra a frente)
        EditPrefab("Assets/Prefabs/Player/Player.prefab", root =>
        {
            SetSprite(root, "Visual", "player", 0, Vector3.one);
            SetSprite(root, "DeadVisual", "player_dead", -3, Vector3.one);
            SetActive(root, "FrontMark", false);
            Transform visual = FindChild(root, "Visual");
            Component attack = root.GetComponent("PlayerAttack");
            if (visual != null && attack != null)
            {
                SerializedObject so = new SerializedObject(attack);
                SerializedProperty r = so.FindProperty("visualRenderer");
                SerializedProperty s = so.FindProperty("armedSprite");
                if (r != null) r.objectReferenceValue = visual.GetComponent<SpriteRenderer>();
                if (s != null) s.objectReferenceValue = LoadSprite("player_bat");
                so.ApplyModifiedProperties();
            }
        });

        // 3) Enemy: idem; a interrogação continua como está
        EditPrefab("Assets/Prefabs/Enemy/Enemy.prefab", root =>
        {
            SetSprite(root, "Visual", "enemy_bat", 0, Vector3.one);
            SetSprite(root, "DeadVisual", "enemy_dead", -3, Vector3.one);
            SetActive(root, "Nose", false);
        });

        // 4) Bastão no chão: desenho do bastão e contorno branco (o script continua piscando o contorno)
        EditPrefab("Assets/Prefabs/WeaponPickup.prefab", root =>
        {
            root.transform.localScale = Vector3.one;
            SpriteRenderer rootRenderer = root.GetComponent<SpriteRenderer>();
            if (rootRenderer != null)
            {
                rootRenderer.sprite = LoadSprite("bat");
                rootRenderer.color = Color.white;
                rootRenderer.sortingOrder = -1;
            }
            SetSprite(root, "Outline", "bat_outline", -2, Vector3.one);
        });

        AssetDatabase.SaveAssets();
        Debug.Log("Artes aplicadas nos prefabs Player, Enemy e WeaponPickup.");
    }

    static void ConfigureSprite(string path)
    {
        ConfigureSprite(path, new Vector2(0.5f, 0.5f));
    }

    static void ConfigureSprite(string path, Vector2 pivot)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("Não achei " + path);
            return;
        }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + name + ".png");
    }

    static void EditPrefab(string path, System.Action<GameObject> edit)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        if (root == null)
        {
            Debug.LogWarning("Não achei " + path);
            return;
        }
        edit(root);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static Transform FindChild(GameObject root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == name) return t;
        }
        Debug.LogWarning(root.name + ": não achei o filho " + name);
        return null;
    }

    static void SetSprite(GameObject root, string child, string sprite, int order, Vector3 scale)
    {
        Transform t = FindChild(root, child);
        if (t == null) return;
        SpriteRenderer r = t.GetComponent<SpriteRenderer>();
        if (r == null) return;
        r.sprite = LoadSprite(sprite);
        r.color = Color.white;
        r.sortingOrder = order;
        t.localScale = scale;
    }

    static void SetActive(GameObject root, string child, bool active)
    {
        Transform t = FindChild(root, child);
        if (t != null) t.gameObject.SetActive(active);
    }
}
