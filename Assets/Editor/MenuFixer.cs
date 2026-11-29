using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ferramentas de editor (não entram no jogo).
// Tools > BACKSEAT > Corrigir botões do menu       (cena Menu)
// Tools > BACKSEAT > Montar tela de fim animada    (cena Main)
public static class MenuFixer
{
    const string EndFolder = "Assets/Art/UI/Screens/";

    [MenuItem("Tools/BACKSEAT/Corrigir botões do menu")]
    public static void FixMenuButtons()
    {
        Transform buttons = FindInScene("Buttons");
        if (buttons == null)
        {
            EditorUtility.DisplayDialog("Corrigir botões", "Abra a cena Menu.", "OK");
            return;
        }

        foreach (Button button in buttons.GetComponentsInChildren<Button>(true))
        {
            Undo.RegisterFullObjectHierarchyUndo(button.gameObject, "Corrigir botões");
            Image own = button.GetComponent<Image>();

            // A arte estava num filho "Image" que cobria o botão: passa a arte para o próprio botão
            Transform child = button.transform.Find("Image");
            if (child != null && own != null)
            {
                Image childImage = child.GetComponent<Image>();
                if (childImage != null && childImage.sprite != null)
                {
                    own.sprite = childImage.sprite;
                }
                Undo.DestroyObjectImmediate(child.gameObject);
            }

            if (own != null)
            {
                own.color = Color.white;
                own.type = Image.Type.Simple;
                button.targetGraphic = own;
            }
            RectTransform rt = button.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(320f, 80f);

            // Posições: Jogar 0, Comandos -100, Sair -200
            string spriteName = own != null && own.sprite != null ? own.sprite.name : "";
            if (spriteName.Contains("jogar")) rt.anchoredPosition = new Vector2(0f, 0f);
            if (spriteName.Contains("comandos")) rt.anchoredPosition = new Vector2(0f, -100f);
            if (spriteName.Contains("sair")) rt.anchoredPosition = new Vector2(0f, -200f);
        }

        // Esconde o texto antigo dos comandos (agora eles ficam no painel)
        Scene scene = SceneManager.GetActiveScene();
        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.gameObject.scene == scene && t.name.StartsWith("WASD"))
            {
                Undo.RecordObject(t.gameObject, "Corrigir botões");
                t.gameObject.SetActive(false);
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Botões do menu corrigidos. Salve a cena (Ctrl+S).");
    }

    [MenuItem("Tools/BACKSEAT/Montar tela de fim animada")]
    public static void BuildAnimatedEndScreen()
    {
        Transform end = FindInScene("EndScreen");
        if (end == null)
        {
            EditorUtility.DisplayDialog("Tela de fim", "Abra a cena Main.", "OK");
            return;
        }
        if (end.GetComponent<EndScreenAnimator>() != null)
        {
            EditorUtility.DisplayDialog("Tela de fim", "A tela de fim já está animada.", "OK");
            return;
        }

        string[] names = { "end_scenery", "end_line1", "end_line2", "end_line3", "end_prompt" };
        foreach (string n in names)
        {
            ConfigureSprite(EndFolder + n + ".png");
        }

        Undo.RegisterFullObjectHierarchyUndo(end.gameObject, "Tela de fim");
        Image background = end.GetComponent<Image>();
        if (background != null)
        {
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(EndFolder + "end_scenery.png");
            background.color = Color.white;
        }

        // Chuva
        GameObject rainGo = new GameObject("Rain", typeof(RectTransform), typeof(RawImage));
        rainGo.transform.SetParent(end, false);
        Stretch(rainGo.GetComponent<RectTransform>());
        RawImage rain = rainGo.GetComponent<RawImage>();
        rain.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/UI/Menu/menu_rain.png");
        rain.raycastTarget = false;

        // Carro
        GameObject carGo = new GameObject("Car", typeof(RectTransform), typeof(Image));
        carGo.transform.SetParent(end, false);
        RectTransform car = carGo.GetComponent<RectTransform>();
        car.sizeDelta = new Vector2(500f, 200f);
        car.anchoredPosition = new Vector2(-10f, -150f);
        Image carImage = carGo.GetComponent<Image>();
        carImage.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Menu/menu_car.png");
        carImage.raycastTarget = false;

        // Frases e aviso do Enter
        CanvasGroup line1 = CreateLine(end, "Line1", "end_line1", 155f, 213f);
        CanvasGroup line2 = CreateLine(end, "Line2", "end_line2", 65f, 108f);
        CanvasGroup line3 = CreateLine(end, "Line3", "end_line3", 65f, 38f);
        CanvasGroup prompt = CreateLine(end, "Prompt", "end_prompt", 80f, -380f);

        EndScreenAnimator animator = end.gameObject.AddComponent<EndScreenAnimator>();
        SerializedObject so = new SerializedObject(animator);
        so.FindProperty("rain").objectReferenceValue = rain;
        so.FindProperty("car").objectReferenceValue = car;
        SerializedProperty lines = so.FindProperty("lines");
        lines.arraySize = 3;
        lines.GetArrayElementAtIndex(0).objectReferenceValue = line1;
        lines.GetArrayElementAtIndex(1).objectReferenceValue = line2;
        lines.GetArrayElementAtIndex(2).objectReferenceValue = line3;
        so.FindProperty("prompt").objectReferenceValue = prompt;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Tela de fim animada montada. Salve a cena (Ctrl+S).");
    }

    static CanvasGroup CreateLine(Transform parent, string name, string sprite, float height, float y)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1920f, height);
        rt.anchoredPosition = new Vector2(0f, y);
        Image img = go.GetComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(EndFolder + sprite + ".png");
        img.raycastTarget = false;
        CanvasGroup group = go.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        return group;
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
        importer.SaveAndReimport();
    }
}
