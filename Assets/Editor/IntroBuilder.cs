using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ferramenta de editor (não entra no jogo).
// Tools > BACKSEAT > Montar intro
// Cria a cena Assets/Scenes/Intro.unity com a cena de abertura, coloca a Intro
// na lista de cenas entre Menu e Main e faz o botão Jogar do Menu carregar a Intro.
public static class IntroBuilder
{
    const string ArtFolder = "Assets/Art/UI/Intro/";
    const string ScenePath = "Assets/Scenes/Intro.unity";
    const string MenuPath = "Assets/Scenes/Menu.unity";

    // Posição Y de cada frase (centro da tela = 0) e em que bloco ela aparece
    static readonly string[] LineNames = { "intro_line1", "intro_line2", "intro_line3", "intro_line4", "intro_line5", "intro_line6", "intro_line7", "intro_line8", "intro_line9" };
    static readonly float[] LineY = { 300f, 200f, 140f, 40f, -20f, -120f, -220f, 80f, -40f };
    static readonly int[] LineBlock = { 0, 1, 1, 2, 2, 3, 4, 5, 6 };
    const int BlockCount = 7;   // blocos 0 a 4 na primeira página, 5 e 6 na última
    const int FirstPageBlocks = 5;

    [MenuItem("Tools/BACKSEAT/Montar intro")]
    public static void BuildIntro()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("Montar intro", "A cena Intro já existe. Montar de novo por cima?", "Montar", "Cancelar"))
        {
            return;
        }

        // Artes: importa como sprite, sem filtro e sem compressão (pixel art)
        string[] art = { "intro_scenery", "intro_car_family", "intro_car_empty", "intro_sedan", "intro_flash", "intro_prompt", "intro_skip" };
        foreach (string n in art) ConfigureSprite(ArtFolder + n + ".png");
        foreach (string n in LineNames) ConfigureSprite(ArtFolder + n + ".png");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Câmera só para limpar a tela de preto (a interface é desenhada por cima)
        GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));   // AudioListener = o "ouvido" da cena
        Camera cam = camGo.GetComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        // Canvas 1920 × 1080, igual ao Menu
        GameObject canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        Transform canvas = canvasGo.transform;

        // Stage: cenário e carros (é o que treme nos tiros)
        RectTransform stage = NewRect("Stage", canvas);
        Stretch(stage);
        Image scenery = NewImage("Scenery", stage, "intro_scenery");
        Stretch(scenery.rectTransform);
        Image familyCar = NewImage("FamilyCar", stage, "intro_car_family");
        familyCar.rectTransform.anchoredPosition = new Vector2(-1250f, -150f);
        Image sedan = NewImage("Sedan", stage, "intro_sedan");
        sedan.rectTransform.anchoredPosition = new Vector2(-1300f, -335f);
        // Clarões ficam dentro do sedã, nas duas janelas
        Image flash1 = NewImage("Flash1", sedan.transform, "intro_flash");
        flash1.rectTransform.anchoredPosition = new Vector2(-70f, 35f);
        Image flash2 = NewImage("Flash2", sedan.transform, "intro_flash");
        flash2.rectTransform.anchoredPosition = new Vector2(35f, 35f);
        flash1.gameObject.SetActive(false);
        flash2.gameObject.SetActive(false);

        // Texto: fundo preto + blocos de frases + aviso do Enter (começa desligado)
        Image textPanel = NewImage("TextPanel", canvas, null);
        textPanel.color = Color.black;
        Stretch(textPanel.rectTransform);
        RectTransform page1 = NewRect("Page1", textPanel.transform);
        Stretch(page1);
        CanvasGroup firstPage = page1.gameObject.AddComponent<CanvasGroup>();
        RectTransform page2 = NewRect("Page2", textPanel.transform);
        Stretch(page2);
        CanvasGroup[] blocks = new CanvasGroup[BlockCount];
        for (int b = 0; b < BlockCount; b++)
        {
            Transform page = b < FirstPageBlocks ? page1 : page2;
            RectTransform block = NewRect("Block" + (b + 1), page);
            Stretch(block);
            blocks[b] = block.gameObject.AddComponent<CanvasGroup>();
            blocks[b].alpha = 0f;
        }
        for (int i = 0; i < LineNames.Length; i++)
        {
            Image line = NewImage("Line" + (i + 1), blocks[LineBlock[i]].transform, LineNames[i]);
            line.rectTransform.anchoredPosition = new Vector2(0f, LineY[i]);
        }
        Image promptImage = NewImage("Prompt", textPanel.transform, "intro_prompt");
        promptImage.rectTransform.anchoredPosition = new Vector2(0f, -380f);
        CanvasGroup prompt = promptImage.gameObject.AddComponent<CanvasGroup>();
        prompt.alpha = 0f;
        textPanel.gameObject.SetActive(false);

        // Chuva por cima do cenário e do texto
        GameObject rainGo = new GameObject("Rain", typeof(RectTransform), typeof(RawImage));
        rainGo.transform.SetParent(canvas, false);
        Stretch(rainGo.GetComponent<RectTransform>());
        RawImage rain = rainGo.GetComponent<RawImage>();
        rain.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/UI/Menu/menu_rain.png");
        rain.raycastTarget = false;

        // Clarão branco da tela inteira
        Image whiteFlash = NewImage("WhiteFlash", canvas, null);
        whiteFlash.color = new Color(1f, 1f, 1f, 0f);
        Stretch(whiteFlash.rectTransform);

        // Preto por cima de tudo (começa cobrindo a tela)
        Image fade = NewImage("Fade", canvas, null);
        fade.color = Color.black;
        Stretch(fade.rectTransform);

        // "[ENTER] PULAR" no canto inferior direito, acima do preto
        Image skipImage = NewImage("SkipHint", canvas, "intro_skip");
        RectTransform skipRt = skipImage.rectTransform;
        skipRt.anchorMin = new Vector2(1f, 0f);
        skipRt.anchorMax = new Vector2(1f, 0f);
        skipRt.pivot = new Vector2(1f, 0f);
        skipRt.anchoredPosition = new Vector2(-20f, 20f);
        CanvasGroup skipHint = skipImage.gameObject.AddComponent<CanvasGroup>();

        // Script da cena, com todos os campos ligados
        GameObject director = new GameObject("IntroCutscene");
        IntroCutscene intro = director.AddComponent<IntroCutscene>();
        SerializedObject so = new SerializedObject(intro);
        so.FindProperty("rain").objectReferenceValue = rain;
        so.FindProperty("stage").objectReferenceValue = stage;
        so.FindProperty("familyCar").objectReferenceValue = familyCar.rectTransform;
        so.FindProperty("familyCarImage").objectReferenceValue = familyCar;
        so.FindProperty("emptySeatSprite").objectReferenceValue = LoadSprite("intro_car_empty");
        so.FindProperty("sedan").objectReferenceValue = sedan.rectTransform;
        SerializedProperty flashes = so.FindProperty("flashes");
        flashes.arraySize = 2;
        flashes.GetArrayElementAtIndex(0).objectReferenceValue = flash1.gameObject;
        flashes.GetArrayElementAtIndex(1).objectReferenceValue = flash2.gameObject;
        so.FindProperty("whiteFlash").objectReferenceValue = whiteFlash;
        so.FindProperty("textPanel").objectReferenceValue = textPanel.gameObject;
        so.FindProperty("firstPage").objectReferenceValue = firstPage;
        SerializedProperty blockProp = so.FindProperty("blocks");
        blockProp.arraySize = FirstPageBlocks;
        for (int b = 0; b < FirstPageBlocks; b++) blockProp.GetArrayElementAtIndex(b).objectReferenceValue = blocks[b];
        SerializedProperty finalProp = so.FindProperty("finalBlocks");
        finalProp.arraySize = BlockCount - FirstPageBlocks;
        for (int b = FirstPageBlocks; b < BlockCount; b++) finalProp.GetArrayElementAtIndex(b - FirstPageBlocks).objectReferenceValue = blocks[b];
        so.FindProperty("prompt").objectReferenceValue = prompt;
        so.FindProperty("skipHint").objectReferenceValue = skipHint;
        so.FindProperty("fade").objectReferenceValue = fade;
        so.FindProperty("nextSceneName").stringValue = "Main";
        so.ApplyModifiedPropertiesWithoutUndo();
        SoundBuilder.WireIntro(intro);   // música, chuva e efeitos

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuild();
        PointMenuToIntro();

        Debug.Log("Intro montada em " + ScenePath + ", colocada na lista de cenas e ligada ao botão Jogar do Menu.");
        EditorUtility.DisplayDialog("Montar intro", "Pronto. A cena Intro foi criada e o Menu agora carrega a Intro.\n\nDê Play na cena Menu para testar.", "OK");
    }

    // Lista de cenas: Menu (0), Intro (1), Main (2)
    static void AddToBuild()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == ScenePath);
        int menuIndex = scenes.FindIndex(s => s.path == MenuPath);
        scenes.Insert(menuIndex >= 0 ? menuIndex + 1 : 0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    // Abre o Menu, troca a cena que o botão Jogar carrega para "Intro" e salva
    static void PointMenuToIntro()
    {
        Scene menu = EditorSceneManager.OpenScene(MenuPath, OpenSceneMode.Single);
        MenuAnimator animator = Object.FindFirstObjectByType<MenuAnimator>(FindObjectsInactive.Include);
        if (animator == null)
        {
            Debug.LogWarning("Não achei o MenuAnimator na cena Menu. Troque o Game Scene Name para Intro à mão.");
            return;
        }
        SerializedObject so = new SerializedObject(animator);
        so.FindProperty("gameSceneName").stringValue = "Intro";
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);
    }

    static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    // Cria uma Image com a arte no tamanho original (sprite null = retângulo de cor)
    static Image NewImage(string name, Transform parent, string sprite)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        if (sprite != null)
        {
            img.sprite = LoadSprite(sprite);
            if (img.sprite != null) img.rectTransform.sizeDelta = img.sprite.rect.size;
        }
        return img;
    }

    static Sprite LoadSprite(string name)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + name + ".png");
        if (s == null) Debug.LogWarning("Não achei a arte " + ArtFolder + name + ".png");
        return s;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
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
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();
    }
}
