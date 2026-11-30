using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// Ferramentas de editor (não entram no jogo) para a ambientação de bar dos anos 30.
// Tools > BACKSEAT > Decorar sala      (cena Main): móveis, chão decorado, rua, porta e carro
// Tools > BACKSEAT > Montar telas      (cena Main): tela de morte, sala limpa com efeito e tela de fim
// Tools > BACKSEAT > Montar comandos   (cena Menu): botão Comandos e painel de comandos
public static class BarDecorator
{
    const string BarFolder = "Assets/Art/Bar/";
    const string TileFolder = "Assets/Art/Bar/Tiles/";
    const string ScreenFolder = "Assets/Art/UI/Screens/";
    const string MenuFolder = "Assets/Art/UI/Menu/";

    // Móveis: vão no Tilemap Walls (bloqueiam passagem e visão, como as paredes)
    static readonly Dictionary<Vector2Int, string> Props = new Dictionary<Vector2Int, string>
    {
        { new Vector2Int(6, 10), "barrel" },
        { new Vector2Int(6, 11), "barrel" },
        { new Vector2Int(8, 12), "table_bl" },
        { new Vector2Int(8, 13), "table_tl" },
        { new Vector2Int(8, 18), "counter" },
        { new Vector2Int(9, 7), "table_bl" },
        { new Vector2Int(9, 8), "table_tl" },
        { new Vector2Int(9, 12), "table_br" },
        { new Vector2Int(9, 13), "table_tr" },
        { new Vector2Int(9, 18), "counter_bottle" },
        { new Vector2Int(10, 7), "table_br" },
        { new Vector2Int(10, 8), "table_tr" },
        { new Vector2Int(10, 18), "counter" },
        { new Vector2Int(11, 18), "counter" },
        { new Vector2Int(12, 2), "bench" },
        { new Vector2Int(12, 18), "counter_glass" },
        { new Vector2Int(13, 2), "bench" },
        { new Vector2Int(13, 18), "counter_bottle" },
        { new Vector2Int(14, 2), "bench" },
        { new Vector2Int(14, 12), "table_bl" },
        { new Vector2Int(14, 13), "table_tl" },
        { new Vector2Int(14, 18), "counter" },
        { new Vector2Int(15, 2), "bench" },
        { new Vector2Int(15, 7), "table_bl" },
        { new Vector2Int(15, 8), "table_tl" },
        { new Vector2Int(15, 12), "table_br" },
        { new Vector2Int(15, 13), "table_tr" },
        { new Vector2Int(15, 18), "counter" },
        { new Vector2Int(16, 2), "bench" },
        { new Vector2Int(16, 7), "table_br" },
        { new Vector2Int(16, 8), "table_tr" },
        { new Vector2Int(16, 18), "counter" },
        { new Vector2Int(17, 2), "bench" },
        { new Vector2Int(17, 18), "counter_bottle" },
        { new Vector2Int(18, 2), "bench" },
        { new Vector2Int(18, 18), "counter" },
        { new Vector2Int(19, 18), "counter" },
        { new Vector2Int(20, 12), "table_bl" },
        { new Vector2Int(20, 13), "table_tl" },
        { new Vector2Int(20, 18), "counter" },
        { new Vector2Int(21, 7), "table_bl" },
        { new Vector2Int(21, 8), "table_tl" },
        { new Vector2Int(21, 12), "table_br" },
        { new Vector2Int(21, 13), "table_tr" },
        { new Vector2Int(21, 18), "counter_bottle" },
        { new Vector2Int(22, 7), "table_br" },
        { new Vector2Int(22, 8), "table_tr" },
        { new Vector2Int(22, 18), "counter_glass" },
        { new Vector2Int(25, 4), "crate" },
        { new Vector2Int(25, 5), "crate" },
        { new Vector2Int(26, 4), "crate" },
        { new Vector2Int(26, 5), "crate" },
        { new Vector2Int(27, 9), "barrel" },
        { new Vector2Int(27, 10), "barrel" },
        { new Vector2Int(27, 11), "barrel" },
        { new Vector2Int(28, 9), "barrel" },
        { new Vector2Int(28, 10), "barrel" },
        { new Vector2Int(28, 11), "barrel" },
        { new Vector2Int(29, 1), "shelf" },
        { new Vector2Int(30, 1), "shelf" },
        { new Vector2Int(30, 8), "crate" },
        { new Vector2Int(30, 18), "crate" },
        { new Vector2Int(31, 1), "shelf" },
        { new Vector2Int(31, 8), "crate" },
        { new Vector2Int(31, 18), "crate" },
        { new Vector2Int(32, 1), "shelf" },
    };

    // Chão decorado: vai no Tilemap Floor (só desenho)
    static readonly Dictionary<Vector2Int, string> Decor = new Dictionary<Vector2Int, string>
    {
        { new Vector2Int(3, 19), "floor_bottle" },
        { new Vector2Int(5, 13), "floor_cards" },
        { new Vector2Int(9, 4), "floor_bottle" },
        { new Vector2Int(11, 10), "floor_glass" },
        { new Vector2Int(12, 20), "floor_glass" },
        { new Vector2Int(13, 16), "floor_puddle" },
        { new Vector2Int(17, 15), "floor_cards" },
        { new Vector2Int(18, 5), "floor_glass" },
        { new Vector2Int(19, 10), "floor_bottle" },
        { new Vector2Int(22, 3), "floor_cards" },
        { new Vector2Int(24, 13), "floor_cards" },
        { new Vector2Int(24, 16), "floor_puddle" },
        { new Vector2Int(30, 4), "floor_puddle" },
        { new Vector2Int(31, 20), "floor_glass" },
        { new Vector2Int(33, 11), "floor_glass" },
        { new Vector2Int(33, 14), "floor_bottle" },
    };

    [MenuItem("Tools/BACKSEAT/Decorar sala")]
    public static void DecorateRoom()
    {
        GameObject grid = GameObject.Find("Grid");
        Tilemap floor = grid != null ? FindTilemap(grid, "Floor") : null;
        Tilemap walls = grid != null ? FindTilemap(grid, "Walls") : null;
        if (floor == null || walls == null)
        {
            EditorUtility.DisplayDialog("Decorar sala", "Abra a cena Main (ela precisa ter o Grid com Floor e Walls).", "OK");
            return;
        }

        string[] barNames = { "counter", "counter_bottle", "counter_glass", "table_tl", "table_tr", "table_bl", "table_br",
                              "crate", "barrel", "shelf", "bench", "floor_bottle", "floor_glass", "floor_puddle",
                              "floor_cards", "street", "door" };
        foreach (string n in barNames)
        {
            ConfigureSprite(BarFolder + n + ".png", 16);
        }

        Undo.RecordObject(floor, "Decorar sala");
        Undo.RecordObject(walls, "Decorar sala");

        foreach (KeyValuePair<Vector2Int, string> p in Props)
        {
            walls.SetTile(new Vector3Int(p.Key.x, p.Key.y, 0), GetTile(p.Value));
        }
        foreach (KeyValuePair<Vector2Int, string> d in Decor)
        {
            floor.SetTile(new Vector3Int(d.Key.x, d.Key.y, 0), GetTile(d.Value));
        }

        // Rua de pedra
        TileBase street = GetTile("street");
        for (int x = 1; x <= 12; x++)
        {
            for (int y = -3; y <= -1; y++)
            {
                floor.SetTile(new Vector3Int(x, y, 0), street);
            }
        }

        // Porta de madeira no lugar do bloqueio da saída
        Transform exitBlock = FindInScene("ExitBlock");
        if (exitBlock != null)
        {
            Undo.RecordObject(exitBlock, "Decorar sala");
            exitBlock.localScale = Vector3.one;
            SpriteRenderer r = exitBlock.GetComponent<SpriteRenderer>();
            if (r != null)
            {
                Undo.RecordObject(r, "Decorar sala");
                r.sprite = LoadSprite(BarFolder + "door.png");
                r.color = Color.white;
                r.sortingOrder = 1;
            }
            BoxCollider2D c = exitBlock.GetComponent<BoxCollider2D>();
            if (c != null)
            {
                Undo.RecordObject(c, "Decorar sala");
                c.size = new Vector2(2f, 1f);
            }
        }

        // Carro na rua com a arte vista de cima
        Transform car = FindInScene("Car");
        if (car != null)
        {
            ConfigureSprite("Assets/Art/Sprites/car_topdown.png", 16);
            Undo.RecordObject(car, "Decorar sala");
            car.localScale = Vector3.one;
            car.position = new Vector3(7f, -2f, 0f);
            SpriteRenderer r = car.GetComponent<SpriteRenderer>();
            if (r != null)
            {
                Undo.RecordObject(r, "Decorar sala");
                r.sprite = LoadSprite("Assets/Art/Sprites/car_topdown.png");
                r.color = Color.white;
                r.sortingOrder = 1;
            }
            BoxCollider2D c = car.GetComponent<BoxCollider2D>();
            if (c != null)
            {
                Undo.RecordObject(c, "Decorar sala");
                c.size = new Vector2(3.4f, 1.9f);
            }
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Sala decorada. Salve a cena (Ctrl+S).");
    }

    [MenuItem("Tools/BACKSEAT/Montar telas")]
    public static void BuildScreens()
    {
        string[] screens = { "death_screen", "room_cleared", "end_screen" };
        foreach (string n in screens)
        {
            ConfigureSprite(ScreenFolder + n + ".png", 100);
        }

        Transform death = FindInScene("DeathScreen");
        Transform end = FindInScene("EndScreen");
        Transform cleared = FindInScene("RoomClearedMessage");
        if (death == null || end == null || cleared == null)
        {
            EditorUtility.DisplayDialog("Montar telas", "Abra a cena Main (ela precisa ter DeathScreen, EndScreen e RoomClearedMessage).", "OK");
            return;
        }

        SetupFullScreenImage(death, ScreenFolder + "death_screen.png");
        SetupFullScreenImage(end, ScreenFolder + "end_screen.png");

        if (cleared.Find("Banner") == null)
        {
            Undo.RegisterFullObjectHierarchyUndo(cleared.gameObject, "Montar telas");

            // O texto antigo some; o objeto passa a cobrir a tela toda
            foreach (Graphic g in cleared.GetComponents<Graphic>())
            {
                g.enabled = false;
            }
            Stretch(cleared.GetComponent<RectTransform>());

            // Clarão branco que cobre a tela e some
            GameObject flash = new GameObject("Flash", typeof(RectTransform), typeof(Image));
            flash.transform.SetParent(cleared, false);
            Stretch(flash.GetComponent<RectTransform>());
            Image flashImage = flash.GetComponent<Image>();
            flashImage.color = new Color(1f, 1f, 1f, 0f);
            flashImage.raycastTarget = false;

            // Faixa "SALA LIMPA" no alto da tela
            GameObject banner = new GameObject("Banner", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            banner.transform.SetParent(cleared, false);
            RectTransform br = banner.GetComponent<RectTransform>();
            br.anchorMin = new Vector2(0f, 1f);
            br.anchorMax = new Vector2(1f, 1f);
            br.pivot = new Vector2(0.5f, 0.5f);
            br.sizeDelta = new Vector2(0f, 220f);
            br.anchoredPosition = new Vector2(0f, -190f);
            Image bannerImage = banner.GetComponent<Image>();
            bannerImage.sprite = LoadSprite(ScreenFolder + "room_cleared.png");
            bannerImage.raycastTarget = false;

            RoomClearedEffect effect = cleared.GetComponent<RoomClearedEffect>();
            if (effect == null)
            {
                effect = cleared.gameObject.AddComponent<RoomClearedEffect>();
            }
            SerializedObject so = new SerializedObject(effect);
            so.FindProperty("banner").objectReferenceValue = br;
            so.FindProperty("bannerGroup").objectReferenceValue = banner.GetComponent<CanvasGroup>();
            so.FindProperty("flash").objectReferenceValue = flashImage;
            so.ApplyModifiedProperties();
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Telas montadas. Salve a cena (Ctrl+S).");
    }

    [MenuItem("Tools/BACKSEAT/Montar comandos")]
    public static void BuildControlsMenu()
    {
        MenuAnimator animator = Object.FindAnyObjectByType<MenuAnimator>();
        Transform buttons = FindInScene("Buttons");
        Transform fade = FindInScene("Fade");
        if (animator == null || buttons == null)
        {
            EditorUtility.DisplayDialog("Montar comandos", "Abra a cena Menu (ela precisa ter o MenuAnimator e o objeto Buttons).", "OK");
            return;
        }
        if (FindInScene("BotaoComandos") != null)
        {
            EditorUtility.DisplayDialog("Montar comandos", "O botão Comandos já existe.", "OK");
            return;
        }

        string[] names = { "btn_comandos", "btn_comandos_hover", "btn_voltar", "btn_voltar_hover" };
        foreach (string n in names)
        {
            ConfigureSprite(MenuFolder + n + ".png", 100);
        }
        ConfigureSprite(ScreenFolder + "controls_panel.png", 100);

        Undo.RegisterFullObjectHierarchyUndo(buttons.gameObject, "Montar comandos");

        // Sair desce uma posição; o texto antigo dos controles some
        foreach (Transform child in buttons)
        {
            Button b = child.GetComponent<Button>();
            if (b == null)
            {
                if (child.GetComponent<Graphic>() != null)
                {
                    child.gameObject.SetActive(false);
                }
                continue;
            }
            Image img = child.GetComponent<Image>();
            if (img != null && img.sprite != null && img.sprite.name.Contains("sair"))
            {
                child.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -200f);
            }
        }

        GameObject commands = CreateButton("BotaoComandos", buttons, "btn_comandos", new Vector2(0f, -100f));
        UnityEventTools.AddPersistentListener(commands.GetComponent<Button>().onClick, animator.ShowControls);

        // Painel de comandos (começa escondido)
        Transform canvas = buttons.parent;
        GameObject panel = new GameObject("ControlsPanel", typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(panel, "Montar comandos");
        panel.transform.SetParent(canvas, false);
        if (fade != null)
        {
            panel.transform.SetSiblingIndex(fade.GetSiblingIndex());
        }
        Stretch(panel.GetComponent<RectTransform>());
        panel.GetComponent<Image>().sprite = LoadSprite(ScreenFolder + "controls_panel.png");

        GameObject back = CreateButton("BotaoVoltar", panel.transform, "btn_voltar", new Vector2(0f, -400f));
        UnityEventTools.AddPersistentListener(back.GetComponent<Button>().onClick, animator.HideControls);
        panel.SetActive(false);

        SerializedObject so = new SerializedObject(animator);
        so.FindProperty("controlsPanel").objectReferenceValue = panel;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Botão Comandos e painel criados. Salve a cena (Ctrl+S).");
    }

    // ---------- ajudantes ----------

    static GameObject CreateButton(string name, Transform parent, string sprite, Vector2 position)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(go, name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(320f, 80f);
        rt.anchoredPosition = position;
        go.GetComponent<Image>().sprite = LoadSprite(MenuFolder + sprite + ".png");
        Button b = go.GetComponent<Button>();
        b.transition = Selectable.Transition.SpriteSwap;
        SpriteState state = new SpriteState();
        state.highlightedSprite = LoadSprite(MenuFolder + sprite + "_hover.png");
        state.pressedSprite = state.highlightedSprite;
        b.spriteState = state;
        return go;
    }

    static void SetupFullScreenImage(Transform t, string spritePath)
    {
        Undo.RegisterFullObjectHierarchyUndo(t.gameObject, "Montar telas");
        Image img = t.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = LoadSprite(spritePath);
            img.color = Color.white;
            img.type = Image.Type.Simple;
        }
        Stretch(t.GetComponent<RectTransform>());
        foreach (Transform child in t)
        {
            child.gameObject.SetActive(false);   // o texto antigo some; o desenho já tem o texto
        }
    }

    static void Stretch(RectTransform rt)
    {
        if (rt == null) return;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    static Tilemap FindTilemap(GameObject grid, string name)
    {
        Transform t = grid.transform.Find(name);
        return t != null ? t.GetComponent<Tilemap>() : null;
    }

    // Acha também objetos desligados, só na cena aberta
    static Transform FindInScene(string name)
    {
        Scene scene = SceneManager.GetActiveScene();
        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.name == name && t.gameObject.scene == scene)
            {
                return t;
            }
        }
        return null;
    }

    static TileBase GetTile(string name)
    {
        string path = TileFolder + name + ".asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Art/Bar/Tiles"))
            {
                AssetDatabase.CreateFolder("Assets/Art/Bar", "Tiles");
            }
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = LoadSprite(BarFolder + name + ".png");
            tile.colliderType = Tile.ColliderType.Grid;
            AssetDatabase.CreateAsset(tile, path);
        }
        return tile;
    }

    static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void ConfigureSprite(string path, float pixelsPerUnit)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("Não achei " + path);
            return;
        }
        if (importer.textureType == TextureImporterType.Sprite && importer.spritePixelsPerUnit == pixelsPerUnit
            && importer.filterMode == FilterMode.Point)
        {
            return;
        }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
    }
}
