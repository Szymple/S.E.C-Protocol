using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

public static class MainMenuBuilder
{
    // Colores del prototipo de Figma
    static readonly Color Background = new Color(0.04f, 0.08f, 0.11f, 1f);
    static readonly Color PanelColor = new Color(0.05f, 0.106f, 0.149f, 0.95f);
    static readonly Color Cyan = new Color(0f, 0.784f, 1f);
    static readonly Color Orange = new Color(1f, 0.478f, 0.102f);
    static readonly Color Red = new Color(1f, 0.18f, 0.3f);
    static readonly Color LabelGray = new Color(0.6f, 0.7f, 0.78f);
    static readonly Color ButtonGray = new Color(0.55f, 0.62f, 0.7f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    [MenuItem("S.E.C./Create Main Menu")]
    public static void CreateMainMenu()
    {
        // Script del menú (si no existe, se crea)
        MainMenu menu = Object.FindObjectOfType<MainMenu>();
        if (menu == null)
        {
            GameObject menuObject = new GameObject("MainMenu");
            menu = menuObject.AddComponent<MainMenu>();
            Undo.RegisterCreatedObjectUndo(menuObject, "Create MainMenu");
        }

        // Canvas
        GameObject root = new GameObject("MainMenuUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.layer = LayerMask.NameToLayer("UI");

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // EventSystem para que funcionen los botones
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
        }

        // Fondo
        Image background = NewImage(root.transform, "Background", Background);
        Stretch(background.rectTransform);

        // Esquinas
        TextMeshProUGUI edition = Label(root.transform, "TextEdition", "WINDOWS PC EDITION", 16, Faded(LabelGray, 0.5f),
                                        TextAlignmentOptions.Right, new Vector2(-40f, -30f), new Vector2(400f, 30f));
        SetAnchor(edition.rectTransform, new Vector2(1f, 1f));

        TextMeshProUGUI version = Label(root.transform, "TextVersion", "S.E.C. PROTOCOL v1.0\nBUILD 2026.12 – PC", 16, Faded(LabelGray, 0.5f),
                                        TextAlignmentOptions.Right, new Vector2(-40f, 30f), new Vector2(500f, 50f));
        SetAnchor(version.rectTransform, new Vector2(1f, 0f));

        // Texto de arriba
        Label(root.transform, "TextSystems", "// SYSTEMS ONLINE //", 20, LabelGray, TextAlignmentOptions.Center,
              new Vector2(0f, 250f), new Vector2(500f, 30f));
        Line(root.transform, "LineLeftTop", new Vector2(-280f, 250f), new Vector2(160f, 1f), Faded(LabelGray, 0.4f));
        Line(root.transform, "LineRightTop", new Vector2(280f, 250f), new Vector2(160f, 1f), Faded(LabelGray, 0.4f));

        // Título
        RectTransform titleBox = Box(root.transform, "TitleBox", new Vector2(0f, 140f), new Vector2(1100f, 170f), Faded(PanelColor, 0.4f));
        Label(titleBox, "TextTitle", "S.E.C. PROTOCOL", 96, Cyan, TextAlignmentOptions.Center, Vector2.zero, new Vector2(1100f, 170f), true);

        // Lema
        Label(root.transform, "TextTagline", "SURVIVE · ADAPT · DOMINATE", 22, LabelGray, TextAlignmentOptions.Center,
              new Vector2(0f, 20f), new Vector2(600f, 30f));
        Line(root.transform, "LineLeftTag", new Vector2(-320f, 20f), new Vector2(80f, 2f), Orange);
        Line(root.transform, "LineRightTag", new Vector2(320f, 20f), new Vector2(80f, 2f), Orange);

        // Panel de controles (empieza oculto)
        GameObject controls = CreateControls(root.transform);

        // Botones
        Button play = MakeButton(root.transform, "ButtonPlay", "PLAY", Cyan, new Vector2(0f, -110f), new Vector2(460f, 80f));
        UnityEventTools.AddPersistentListener(play.onClick, menu.Jugar);

        Button controlsButton = MakeButton(root.transform, "ButtonControls", "CONTROLS", ButtonGray, new Vector2(0f, -210f), new Vector2(460f, 80f));
        UnityEventTools.AddBoolPersistentListener(controlsButton.onClick, controls.SetActive, true);

        Button quit = MakeButton(root.transform, "ButtonQuit", "QUIT", Red, new Vector2(0f, -310f), new Vector2(460f, 80f));
        UnityEventTools.AddPersistentListener(quit.onClick, menu.Salir);

        // El panel de controles va encima de todo
        controls.transform.SetAsLastSibling();
        controls.SetActive(false);

        // Apagar el menú de prueba
        GameObject old = GameObject.Find("Canvas");
        if (old != null)
        {
            Undo.RecordObject(old, "Disable old menu");
            old.SetActive(false);
        }

        Undo.RegisterCreatedObjectUndo(root, "Create Main Menu");
        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);

        Debug.Log("Main menu created and connected to MainMenu.");
    }

    // Panel con la lista de teclas
    static GameObject CreateControls(Transform parent)
    {
        Image overlay = NewImage(parent, "PanelControls", new Color(0f, 0f, 0f, 0.85f));
        overlay.raycastTarget = true;
        Stretch(overlay.rectTransform);

        RectTransform box = Box(overlay.transform, "Box", Vector2.zero, new Vector2(720f, 680f), PanelColor);
        Label(box, "Title", "CONTROLS", 56, Cyan, TextAlignmentOptions.Center, new Vector2(0f, 280f), new Vector2(500f, 70f), true);

        string[,] keys =
        {
            { "MOVE", "W  A  S  D" },
            { "LOOK / AIM", "MOUSE" },
            { "SPRINT", "SHIFT" },
            { "JUMP / DOUBLE JUMP", "SPACE" },
            { "CROUCH", "CTRL  /  C" },
            { "SHOOT", "LEFT CLICK" },
            { "RELOAD", "R" },
            { "SWITCH WEAPON", "1 / 2 / 3  ·  WHEEL" },
            { "PAUSE", "ESC" }
        };

        for (int i = 0; i < keys.GetLength(0); i++)
        {
            float y = 200f - i * 48f;
            Label(box, $"Action{i}", keys[i, 0], 22, LabelGray, TextAlignmentOptions.Left, new Vector2(-150f, y), new Vector2(320f, 40f));
            Label(box, $"Key{i}", keys[i, 1], 22, Cyan, TextAlignmentOptions.Right, new Vector2(150f, y), new Vector2(320f, 40f), true);
        }

        Button back = MakeButton(box, "ButtonBack", "BACK", ButtonGray, new Vector2(0f, -280f), new Vector2(360f, 70f));
        UnityEventTools.AddBoolPersistentListener(back.onClick, overlay.gameObject.SetActive, false);

        return overlay.gameObject;
    }

    // Funciones de ayuda
    static Color Faded(Color color, float alpha)
    {
        return new Color(color.r, color.g, color.b, alpha);
    }

    static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void SetAnchor(RectTransform rt, Vector2 anchor)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
    }

    static void SetRect(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size)
    {
        SetAnchor(rt, anchor);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static Image NewImage(Transform parent, string name, Color color)
    {
        Image img = NewRect(name, parent).gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    // Borde de 4 líneas finas (no tapa el fondo semitransparente)
    static void AddBorder(GameObject go, Color color)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        Edge(rt, "BorderTop", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 2f), color);
        Edge(rt, "BorderBottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 2f), color);
        Edge(rt, "BorderLeft", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(2f, 0f), color);
        Edge(rt, "BorderRight", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(2f, 0f), color);
    }

    static void Edge(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Color color)
    {
        Image img = NewImage(parent, name, color);
        RectTransform rt = img.rectTransform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;
    }

    // Recuadro oscuro con borde cian
    static RectTransform Box(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        Image img = NewImage(parent, name, color);
        SetRect(img.rectTransform, Center, position, size);
        AddBorder(img.gameObject, Faded(Cyan, 0.4f));
        return img.rectTransform;
    }

    static void Line(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        Image img = NewImage(parent, name, color);
        SetRect(img.rectTransform, Center, position, size);
    }

    static TextMeshProUGUI Label(Transform parent, string name, string text, float size, Color color,
                                 TextAlignmentOptions alignment, Vector2 position, Vector2 boxSize, bool bold = false)
    {
        RectTransform rt = NewRect(name, parent);
        SetRect(rt, Center, position, boxSize);

        TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.enableWordWrapping = false;
        tmp.raycastTarget = false;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        return tmp;
    }

    // Botón con borde de color (el On Click se conecta afuera)
    static Button MakeButton(Transform parent, string name, string text, Color color, Vector2 position, Vector2 size)
    {
        // Fondo oscuro del mismo tono que el botón
        Image img = NewImage(parent, name, new Color(color.r * 0.25f, color.g * 0.25f, color.b * 0.25f, 0.95f));
        img.raycastTarget = true;
        SetRect(img.rectTransform, Center, position, size);
        AddBorder(img.gameObject, color);

        Button button = img.gameObject.AddComponent<Button>();
        button.targetGraphic = img;
        button.navigation = new Navigation { mode = Navigation.Mode.None };

        // Normal un poco apagado, al pasar el mouse se ilumina
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.55f, 0.55f, 0.55f, 1f);
        colors.selectedColor = colors.normalColor;
        colors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.5f);
        button.colors = colors;

        Label(img.transform, "Text", text, 32, color, TextAlignmentOptions.Center, Vector2.zero, size, true);
        return button;
    }
}