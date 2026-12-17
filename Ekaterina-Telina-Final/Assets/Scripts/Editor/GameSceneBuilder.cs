using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Tools > Build Game Scene: creates Assets/Scenes/GameScene.unity and adds it to Build Settings.
public static class GameSceneBuilder
{
    const string ScenePath = "Assets/Scenes/GameScene.unity";
    const string TilePath = "Assets/Sprite/Tiles/Tile_";
    static readonly string[] Colors = { "Yellow", "Orange", "Red", "Pink", "Green", "Blue", "Sky", "Purple" };

    [MenuItem("Tools/Build Game Scene")]
    static void Build()
    {
        if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Build Game Scene", "GameScene already exists. Overwrite it?", "Overwrite", "Cancel")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(48, 48, 48, 255);

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule))
            .GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).transform;
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Board
        var board = CreateRect("Board", canvas, Vector2.zero, new Vector2(1920, 1080)).gameObject.AddComponent<Board>();
        board.grid = CreateRect("Grid", board.transform, new Vector2(0, 150), Vector2.one * 12 * board.cellSize);
        var tray = CreateRect("Tray", board.transform, new Vector2(0, -370), new Vector2(1050, 220));
        board.slots = Enumerable.Range(0, 3).Select(i => (Transform)CreateRect("Slot" + (i + 1), tray, new Vector2((i - 1) * 350, 0), Vector2.one * 200)).ToArray();
        board.tileSprites = Colors.Select(c => LoadSprite(TilePath + c + ".png")).ToArray();
        board.emptySprite = LoadSprite(TilePath + "Empty.png");

        // Game over panel
        var panel = CreateRect("GameOver", canvas, Vector2.zero, Vector2.zero);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.6f);
        var window = CreateRect("Window", panel, Vector2.zero, new Vector2(600, 380));
        AddImage(window, new Color32(70, 70, 70, 255));
        CreateLabel(CreateRect("Title", window, new Vector2(0, 90), new Vector2(560, 100)), "GAME OVER", 64);

        var gameOver = panel.gameObject.AddComponent<GameOverPanel>();
        gameOver.panel = panel.gameObject.AddComponent<CanvasGroup>();
        gameOver.window = window;
        gameOver.retryButton = CreateButton("RetryButton", window, new Vector2(-130, -80), "Retry", "Green");
        gameOver.menuButton = CreateButton("MenuButton", window, new Vector2(130, -80), "Menu", "SkyBlue");
        board.gameOver = gameOver;

        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Exists(s => s.path == ScenePath)) scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    static RectTransform CreateRect(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static Image AddImage(Component target, Color color)
    {
        var img = target.gameObject.AddComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = color;
        return img;
    }

    static void CreateLabel(RectTransform rt, string text, float size)
    {
        var label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Anton SDF.asset");
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }

    static Button CreateButton(string name, Transform parent, Vector2 pos, string text, string color)
    {
        var rt = CreateRect(name, parent, pos, Vector2.one * 130);
        var button = rt.gameObject.AddComponent<Button>();
        var image = rt.gameObject.AddComponent<Image>();
        image.sprite = LoadSprite("Assets/Sprite/PlasticUI/PlasticButton_" + color + ".png");
        image.preserveAspect = true;
        button.targetGraphic = image;
        rt.gameObject.AddComponent<ButtonPunch>();
        var label = CreateRect("Text", rt, new Vector2(0, 95), new Vector2(200, 50));
        CreateLabel(label, text, 36);
        return button;
    }

    static Sprite LoadSprite(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
