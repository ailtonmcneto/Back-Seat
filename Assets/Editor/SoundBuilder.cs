using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Ferramenta de editor (não entra no jogo).
// Tools > BACKSEAT > Montar sons
// Liga músicas e efeitos nas cenas Menu, Intro e Main e salva as três.
public static class SoundBuilder
{
    const string Sfx = "Assets/Audio/SFX/";
    const string Music = "Assets/Audio/Music/";

    [MenuItem("Tools/BACKSEAT/Montar sons")]
    public static void BuildSounds()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        string report = "";
        report += WireMenu() ? "Menu: ok\n" : "Menu: não achei o MenuAnimator\n";
        report += WireIntroScene() ? "Intro: ok\n" : "Intro: não achei (rode Montar intro antes)\n";
        report += WireMain() ? "Main: ok\n" : "Main: não achei a cena\n";

        EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);
        Debug.Log("Sons montados.\n" + report);
        EditorUtility.DisplayDialog("Montar sons", report + "\nDê Play na cena Menu para ouvir.", "OK");
    }

    // ---------- Menu ----------
    static bool WireMenu()
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);
        MenuAnimator animator = Object.FindFirstObjectByType<MenuAnimator>(FindObjectsInactive.Include);
        if (animator == null) return false;

        AudioSource music = GetSource("MenuMusic", Clip(Music + "music_menu.ogg"), 0.6f, true);
        AudioSource sfx = GetSource("MenuSfx", null, 0.9f, false);

        SerializedObject so = new SerializedObject(animator);
        so.FindProperty("musicSource").objectReferenceValue = music;
        so.FindProperty("sfxSource").objectReferenceValue = sfx;
        so.FindProperty("carClip").objectReferenceValue = Clip(Sfx + "car_start.wav");
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return true;
    }

    // ---------- Intro ----------
    static bool WireIntroScene()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Intro.unity") == null) return false;
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Intro.unity", OpenSceneMode.Single);
        IntroCutscene intro = Object.FindFirstObjectByType<IntroCutscene>(FindObjectsInactive.Include);
        if (intro == null) return false;
        WireIntro(intro);

        // Sem AudioListener (o "ouvido" da cena) nenhum som toca: põe um na câmera se faltar
        if (Object.FindFirstObjectByType<AudioListener>(FindObjectsInactive.Include) == null)
        {
            Camera cam = Object.FindFirstObjectByType<Camera>(FindObjectsInactive.Include);
            if (cam != null) cam.gameObject.AddComponent<AudioListener>();
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return true;
    }

    // Também chamado pelo "Montar intro", para a cena nova já nascer com som
    public static void WireIntro(IntroCutscene intro)
    {
        AudioSource music = GetSource("IntroMusic", null, 0.6f, false);
        AudioSource rain = GetSource("IntroRain", Clip(Sfx + "rain_loop.wav"), 0.5f, true);
        AudioSource sfx = GetSource("IntroSfx", null, 0.9f, false);

        SerializedObject so = new SerializedObject(intro);
        so.FindProperty("music").objectReferenceValue = music;
        so.FindProperty("rainSource").objectReferenceValue = rain;
        so.FindProperty("sfx").objectReferenceValue = sfx;
        so.FindProperty("tensionMusic").objectReferenceValue = Clip(Music + "music_intro_tension.ogg");
        so.FindProperty("textMusic").objectReferenceValue = Clip(Music + "music_intro_text.ogg");
        so.FindProperty("carArriveClip").objectReferenceValue = Clip(Sfx + "car_arrive.wav");
        so.FindProperty("sedanArriveClip").objectReferenceValue = Clip(Sfx + "sedan_arrive.wav");
        so.FindProperty("gunshotClip").objectReferenceValue = Clip(Sfx + "gunshot.wav");
        so.FindProperty("carLeaveClip").objectReferenceValue = Clip(Sfx + "car_leave.wav");
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- Main ----------
    static bool WireMain()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Main.unity") == null) return false;
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);

        GameObject go = GameObject.Find("GameAudio");
        if (go == null) go = new GameObject("GameAudio");
        GameAudio audio = go.GetComponent<GameAudio>();
        if (audio == null) audio = go.AddComponent<GameAudio>();

        AudioSource sfx = GetSource("GameSfx", null, 0.9f, false);
        AudioSource music = GetSource("GameMusic", null, 0.45f, false);
        sfx.transform.SetParent(go.transform, false);
        music.transform.SetParent(go.transform, false);

        SerializedObject so = new SerializedObject(audio);
        so.FindProperty("sfx").objectReferenceValue = sfx;
        so.FindProperty("music").objectReferenceValue = music;
        SerializedProperty steps = so.FindProperty("footsteps");
        steps.arraySize = 2;
        steps.GetArrayElementAtIndex(0).objectReferenceValue = Clip(Sfx + "footstep_1.wav");
        steps.GetArrayElementAtIndex(1).objectReferenceValue = Clip(Sfx + "footstep_2.wav");
        so.FindProperty("punchSwing").objectReferenceValue = Clip(Sfx + "punch_swing.wav");
        so.FindProperty("punchHit").objectReferenceValue = Clip(Sfx + "punch_hit.wav");
        so.FindProperty("batSwing").objectReferenceValue = Clip(Sfx + "bat_swing.wav");
        so.FindProperty("batHit").objectReferenceValue = Clip(Sfx + "bat_hit.wav");
        so.FindProperty("bodyFall").objectReferenceValue = Clip(Sfx + "body_fall.wav");
        so.FindProperty("roomCleared").objectReferenceValue = Clip(Sfx + "room_cleared.wav");
        so.FindProperty("carStart").objectReferenceValue = Clip(Sfx + "car_start.wav");
        so.FindProperty("endMusic").objectReferenceValue = Clip(Music + "music_end.ogg");
        so.FindProperty("gameplayMusic").objectReferenceValue = Clip(Music + "music_gameplay.ogg");
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return true;
    }

    // Acha (pelo nome) ou cria um objeto com AudioSource 2D na cena aberta
    static AudioSource GetSource(string name, AudioClip clip, float volume, bool playLoop)
    {
        GameObject go = GameObject.Find(name);
        if (go == null) go = new GameObject(name);
        AudioSource source = go.GetComponent<AudioSource>();
        if (source == null) source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.loop = playLoop;
        source.playOnAwake = playLoop;
        source.spatialBlend = 0f;   // 2D: mesmo volume em qualquer lugar da tela
        return source;
    }

    static AudioClip Clip(string path)
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (clip == null) Debug.LogWarning("Não achei o som " + path);
        return clip;
    }
}
