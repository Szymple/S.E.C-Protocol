using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

public static class PanelBuilder
{
    // Colores del prototipo de Figma
    static readonly Color PanelColor = new Color(0.05f, 0.106f, 0.149f, 0.95f);
    static readonly Color Dim = new Color(0f, 0f, 0f, 0.85f);
    static readonly Color Cyan = new Color(0f, 0.784f, 1f);
    static readonly Color Orange = new Color(1f, 0.478f, 0.102f);
    static readonly Color Red = new Color(1f, 0.18f, 0.3f);
    static readonly Color Gold = new Color(1f, 0.784f, 0.239f);
    static readonly Color Yellow = new Color(1f, 0.824f, 0.247f);
    static readonly Color Purple = new Color(0.706f, 0.361f, 1f);
    static readonly Color LabelGray = new Color(0.6f, 0.7f, 0.78f);
    static readonly Color ButtonGray = new Color(0.55f, 0.62f, 0.7f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    [MenuItem("S.E.C./Create Panels")]
    public static void CreatePanels()
    {
        GameManager gm = Object.FindObjectOfType<GameManager>();
        if (gm == null)
        {
            EditorUtility.DisplayDialog("Create Panels", "No GameManager found in the scene.", "OK");
            return;
        }

        // Canvas de los paneles (encima del HUD)
        GameObject root = new GameObject("Panels", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.layer = LayerMask.NameToLayer("UI");

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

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

        GameObject pause = CreatePause(root.transform, gm);
        GameObject gameOver = CreateEndPanel(root.transform, gm, "PanelGameOver", "GAME OVER", Red,
                                             "YOU FELL ON WAVE <color=#FF7A1A>{0}</color>", false);
        GameObject victory = CreateEndPanel(root.transform, gm, "PanelVictory", "VICTORY", Gold,
                                            "WAVE <color=#FFC83D>{0}</color> CLEARED", true);

        // Conectar con el GameManager
        Undo.RecordObject(gm, "Assign Panels");
        gm.pausePanel = pause;
        gm.gameOverPanel = gameOver;
        gm.victoryPanel = victory;

        // GameStats ya no escribe en los textos de prueba
        GameStats gs = Object.FindObjectOfType<GameStats>();
        if (gs != null)
        {
            Undo.RecordObject(gs, "Clear old stats texts");
            gs.gameOverStatsText = null;
            gs.victoryStatsText = null;
        }

        // Apagar los paneles de prueba
        GameObject old = GameObject.Find("HUD_Temporal");
        if (old != null)
        {
            Undo.RecordObject(old, "Disable HUD_Temporal");
            old.SetActive(false);
        }

        pause.SetActive(false);
        gameOver.SetActive(false);
        victory.SetActive(false);

        Undo.RegisterCreatedObjectUndo(root, "Create Panels");
        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);

        Debug.Log("Panels created and connected to the GameManager.");
    }

    // Pausa
    static GameObject CreatePause(Transform parent, GameManager gm)
    {
        GameObject panel = Overlay(parent, "PanelPause");
        RectTransform box = Box(panel.transform, "Box", Vector2.zero, new Vector2(560f, 640f));

        // Título
        Label(box, "Title", "PAUSED", 64, Cyan, TextAlignmentOptions.Center, new Vector2(0f, 250f), new Vector2(360f, 80f), true);
        Line(box, "LineLeft", new Vector2(-215f, 250f), new Vector2(90f, 2f), Cyan);
        Line(box, "LineRight", new Vector2(215f, 250f), new Vector2(90f, 2f), Cyan);

        // Oleada, tiempo y bajas
        Color soft = new Color(Cyan.r, Cyan.g, Cyan.b, 0.3f);
        Line(box, "DividerTop", new Vector2(0f, 190f), new Vector2(560f, 1f), soft);

        StatsDisplay stats = panel.AddComponent<StatsDisplay>();
        stats.subtitleFormat = "";

        Label(box, "WaveLabel", "WAVE", 18, LabelGray, TextAlignmentOptions.Center, new Vector2(-180f, 150f), new Vector2(160f, 25f));
        Label(box, "TimeLabel", "TIME", 18, LabelGray, TextAlignmentOptions.Center, new Vector2(0f, 150f), new Vector2(160f, 25f));
        Label(box, "KillsLabel", "KILLS", 18, LabelGray, TextAlignmentOptions.Center, new Vector2(180f, 150f), new Vector2(160f, 25f));
        stats.waveText = Label(box, "WaveValue", "0", 44, Orange, TextAlignmentOptions.Center, new Vector2(-180f, 110f), new Vector2(160f, 55f), true);
        stats.timeText = Label(box, "TimeValue", "00:00", 44, Cyan, TextAlignmentOptions.Center, new Vector2(0f, 110f), new Vector2(160f, 55f), true);
        stats.killsText = Label(box, "KillsValue", "0", 44, Color.white, TextAlignmentOptions.Center, new Vector2(180f, 110f), new Vector2(160f, 55f), true);
        Line(box, "DividerLeft", new Vector2(-90f, 128f), new Vector2(1f, 70f), soft);
        Line(box, "DividerRight", new Vector2(90f, 128f), new Vector2(1f, 70f), soft);
        Line(box, "DividerBottom", new Vector2(0f, 70f), new Vector2(560f, 1f), soft);

        // Botones
        MakeButton(box, "ButtonResume", "RESUME", Cyan, new Vector2(0f, 10f), new Vector2(440f, 70f), gm.Reanudar);
        MakeButton(box, "ButtonRestart", "RESTART", Orange, new Vector2(0f, -80f), new Vector2(440f, 70f), gm.Reiniciar);
        Line(box, "DividerButtons", new Vector2(0f, -140f), new Vector2(440f, 1f), soft);
        MakeButton(box, "ButtonMenu", "MAIN MENU", Red, new Vector2(0f, -200f), new Vector2(440f, 70f), gm.IrAlMenu);

        Label(box, "Hint", "Press ESC to resume", 18, LabelGray, TextAlignmentOptions.Center, new Vector2(0f, -275f), new Vector2(440f, 30f));
        return panel;
    }

    // Game Over y Victoria (mismo diseño, distinto color)
    static GameObject CreateEndPanel(Transform parent, GameManager gm, string name, string title, Color color,
                                     string subtitle, bool isVictory)
    {
        GameObject panel = Overlay(parent, name);
        Transform t = panel.transform;

        Label(t, "Title", title, 120, color, TextAlignmentOptions.Center, new Vector2(0f, 340f), new Vector2(1200f, 150f), true);

        StatsDisplay stats = panel.AddComponent<StatsDisplay>();
        stats.subtitleFormat = subtitle;
        stats.subtitleText = Label(t, "Subtitle", "", 28, LabelGray, TextAlignmentOptions.Center, new Vector2(0f, 245f), new Vector2(900f, 40f));

        // Tarjetas de estadísticas
        stats.timeText = Card(t, "CardTime", "SURVIVAL TIME", Cyan, new Vector2(-200f, 130f), new Vector2(380f, 110f));
        stats.killsText = Card(t, "CardKills", "TOTAL KILLS", Orange, new Vector2(200f, 130f), new Vector2(380f, 110f));
        stats.waveText = Card(t, "CardWave", "WAVE REACHED", color, new Vector2(-200f, 0f), new Vector2(380f, 110f));
        stats.accuracyText = Card(t, "CardAccuracy", "ACCURACY", Yellow, new Vector2(200f, 0f), new Vector2(380f, 110f));
        stats.damageText = Card(t, "CardDamage", "DAMAGE TAKEN", Purple, new Vector2(0f, -130f), new Vector2(780f, 110f));

        // Botones
        if (isVictory)
        {
            MakeButton(t, "ButtonContinue", "KEEP PLAYING", Gold, new Vector2(-265f, -270f), new Vector2(250f, 70f), gm.SeguirJugando);
            MakeButton(t, "ButtonRestart", "PLAY AGAIN", Cyan, new Vector2(0f, -270f), new Vector2(250f, 70f), gm.Reiniciar);
            MakeButton(t, "ButtonMenu", "MAIN MENU", ButtonGray, new Vector2(265f, -270f), new Vector2(250f, 70f), gm.IrAlMenu);
        }
        else
        {
            MakeButton(t, "ButtonRestart", "PLAY AGAIN", Cyan, new Vector2(-200f, -270f), new Vector2(380f, 70f), gm.Reiniciar);
            MakeButton(t, "ButtonMenu", "MAIN MENU", ButtonGray, new Vector2(200f, -270f), new Vector2(380f, 70f), gm.IrAlMenu);
        }

        return panel;
    }

    // Funciones de ayuda
    static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void SetRect(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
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

    // Fondo oscuro que tapa todo el juego
    static GameObject Overlay(Transform parent, string name)
    {
        Image img = NewImage(parent, name, Dim);
        img.raycastTarget = true;
        Stretch(img.rectTransform);
        return img.gameObject;
    }

    // Recuadro oscuro con borde cian
    static RectTransform Box(Transform parent, string name, Vector2 position, Vector2 size)
    {
        Image img = NewImage(parent, name, PanelColor);
        SetRect(img.rectTransform, Center, position, size);
        AddBorder(img.gameObject, new Color(Cyan.r, Cyan.g, Cyan.b, 0.5f));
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

    // Tarjeta con etiqueta pequeña y valor grande
    static TextMeshProUGUI Card(Transform parent, string name, string label, Color valueColor, Vector2 position, Vector2 size)
    {
        RectTransform card = Box(parent, name, position, size);
        Label(card, "Label", label, 18, LabelGray, TextAlignmentOptions.Left,
              new Vector2(0f, size.y / 2f - 25f), new Vector2(size.x - 40f, 25f));
        return Label(card, "Value", "0", 54, valueColor, TextAlignmentOptions.Left,
                     new Vector2(0f, -15f), new Vector2(size.x - 40f, 60f), true);
    }

    // Botón con borde de color, conectado a una función del GameManager
    static void MakeButton(Transform parent, string name, string text, Color color, Vector2 position, Vector2 size, UnityAction action)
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

        Label(img.transform, "Text", text, 30, color, TextAlignmentOptions.Center, Vector2.zero, size, true);

        // Queda guardado en el On Click, igual que hacerlo a mano
        UnityEventTools.AddPersistentListener(button.onClick, action);
    }
}