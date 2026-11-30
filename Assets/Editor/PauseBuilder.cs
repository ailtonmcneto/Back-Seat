using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ferramenta de editor (não entra no jogo).
// Tools > BACKSEAT > Montar pausa   (com a cena Main aberta)
// Cria a tela de pausa no Canvas da Main e o objeto PauseMenu com tudo ligado.
public static class PauseBuilder
{
    const string ArtFolder = "Assets/Art/UI/Pause/";

    [MenuItem("Tools/BACKSEAT/Montar pausa")]
    public static void BuildPause()
    {
        Transform death = FindInScene("DeathScreen");
        Transform end = FindInScene("EndScreen");
        if (death == null || end == null)
        {
            EditorUtility.DisplayDialog("Montar pausa", "Abra a cena Main.", "OK");
            return;
        }
        if (FindInScene("PauseScreen") != null)
        {
            EditorUtility.DisplayDialog("Montar pausa", "A pausa já está montada nesta cena.", "OK");
            return;
        }

        string[] art = { "pause_title", "pause_hint", "btn_continuar", "btn_continuar_hover",
                         "btn_sair_fase", "btn_sair_fase_hover", "btn_sair_jogo", "btn_sair_jogo_hover" };
        foreach (string n in art) ConfigureSprite(ArtFolder + n + ".png");

        Transform canvas = death.GetComponentInParent<Canvas>().transform;

        // Objeto sempre ligado com o script
        GameObject managerGo = new GameObject("PauseMenu");
        Undo.RegisterCreatedObjectUndo(managerGo, "Montar pausa");
        PauseMenu pause = managerGo.AddComponent<PauseMenu>();

        // Painel: fundo preto transparente cobrindo tudo, por cima das outras telas
        GameObject panelGo = new GameObject("PauseScreen", typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(panelGo, "Montar pausa");
        panelGo.transform.SetParent(canvas, false);
        panelGo.transform.SetAsLastSibling();
        Stretch(panelGo.GetComponent<RectTransform>());
        Image dim = panelGo.GetComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.75f);   // bloqueia cliques no jogo atrás

        NewImage("Title", panelGo.transform, "pause_title", 250f);
        Button cont = NewButton("BotaoContinuar", panelGo.transform, "btn_continuar", 40f);
        Button quitStage = NewButton("BotaoSairFase", panelGo.transform, "btn_sair_fase", -70f);
        Button quitGame = NewButton("BotaoSairJogo", panelGo.transform, "btn_sair_jogo", -180f);
        NewImage("Hint", panelGo.transform, "pause_hint", -360f);

        UnityEventTools.AddPersistentListener(cont.onClick, new UnityAction(pause.Resume));
        UnityEventTools.AddPersistentListener(quitStage.onClick, new UnityAction(pause.QuitToMenu));
        UnityEventTools.AddPersistentListener(quitGame.onClick, new UnityAction(pause.QuitGame));
        panelGo.SetActive(false);

        SerializedObject so = new SerializedObject(pause);
        so.FindProperty("panel").objectReferenceValue = panelGo;
        SerializedProperty blockers = so.FindProperty("blockers");
        blockers.arraySize = 2;
        blockers.GetArrayElementAtIndex(0).objectReferenceValue = death.gameObject;
        blockers.GetArrayElementAtIndex(1).objectReferenceValue = end.gameObject;
        so.ApplyModifiedProperties();

        // Botões só funcionam com um EventSystem na cena
        if (Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include) == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Undo.RegisterCreatedObjectUndo(es, "Montar pausa");
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Pausa montada. Salve a cena (Ctrl+S).");
    }

    static Image NewImage(string name, Transform parent, string sprite, float y)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + sprite + ".png");
        img.raycastTarget = false;
        if (img.sprite != null) img.rectTransform.sizeDelta = img.sprite.rect.size;
        img.rectTransform.anchoredPosition = new Vector2(0f, y);
        return img;
    }

    // Botão com a arte normal e a arte invertida quando o mouse passa por cima
    static Button NewButton(string name, Transform parent, string sprite, float y)
    {
        Image img = NewImage(name, parent, sprite, y);
        img.raycastTarget = true;
        Button button = img.gameObject.AddComponent<Button>();
        button.targetGraphic = img;
        button.transition = Selectable.Transition.SpriteSwap;
        Sprite hover = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + sprite + "_hover.png");
        SpriteState state = new SpriteState { highlightedSprite = hover, pressedSprite = hover, selectedSprite = null };
        button.spriteState = state;
        Navigation nav = button.navigation;
        nav.mode = Navigation.Mode.None;   // sem seleção pelo teclado (evita botão "preso" invertido)
        button.navigation = nav;
        return button;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static Transform FindInScene(string name)
    {
        Scene scene = SceneManager.GetActiveScene();
        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.name == name && t.gameObject.scene == scene) return t;
        }
        return null;
    }

    static void ConfigureSprite(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("Não achei " + path);
            return;
        }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.SaveAndReimport();
    }
}
