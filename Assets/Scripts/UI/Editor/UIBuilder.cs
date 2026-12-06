using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class UIBuilder
{
    // Colores del prototipo de Figma
    static readonly Color PanelColor = new Color(0.05f, 0.106f, 0.149f, 0.75f); // #0D1B26
    static readonly Color Cyan = new Color(0f, 0.784f, 1f);                     // #00C8FF
    static readonly Color Orange = new Color(1f, 0.478f, 0.102f);               // #FF7A1A
    static readonly Color Green = new Color(0.169f, 0.839f, 0.482f);            // #2BD67B
    static readonly Color LabelGray = new Color(0.6f, 0.7f, 0.78f);
    static readonly Color BarBackground = new Color(1f, 1f, 1f, 0.12f);

    static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    static readonly Vector2 TopRight = new Vector2(1f, 1f);
    static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
    static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    static readonly Vector2 BottomRight = new Vector2(1f, 0f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    [MenuItem("S.E.C./Create HUD")]
    public static void CreateHUD()
    {
        if (GameObject.Find("HUD") != null &&
            !EditorUtility.DisplayDialog("Create HUD", "There is already an object called HUD in the scene. Create another one?", "Create", "Cancel"))
            return;

        // Canvas
        GameObject root = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        root.layer = LayerMask.NameToLayer("UI");

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        PlayerHUD hud = root.AddComponent<PlayerHUD>();

        // Arriba izquierda: ESC
        RectTransform esc = Panel(root.transform, "PanelEsc", TopLeft, new Vector2(30f, -30f), new Vector2(140f, 50f));
        Label(esc, "TextEsc", "|| ESC", 24, LabelGray, TextAlignmentOptions.Center, Vector2.zero, new Vector2(140f, 50f));

        // Arriba centro: tiempo
        RectTransform time = Panel(root.transform, "PanelTime", TopCenter, new Vector2(0f, -30f), new Vector2(260f, 90f));
        Label(time, "LabelTime", "TIME", 18, LabelGray, TextAlignmentOptions.Center, new Vector2(0f, 24f), new Vector2(260f, 25f));
        hud.timeText = Label(time, "TextTime", "00:00", 46, Cyan, TextAlignmentOptions.Center, new Vector2(0f, -12f), new Vector2(260f, 55f), true);

        TextMeshProUGUI nextWave = Label(root.transform, "TextNextWave", "NEXT WAVE IN 5", 24, Color.white,
                                          TextAlignmentOptions.Center, new Vector2(0f, -140f), new Vector2(600f, 40f));
        SetAnchor(nextWave.rectTransform, TopCenter);
        hud.nextWaveText = nextWave;

        // Arriba centro: aviso de oleada completada
        WaveClearPopup popup = root.AddComponent<WaveClearPopup>();
        RectTransform clear = Panel(root.transform, "PanelWaveClear", TopCenter, new Vector2(0f, -190f), new Vector2(360f, 120f));
        popup.popup = clear.gameObject;
        popup.titleText = Label(clear, "TextTitle", "WAVE 1 CLEAR", 30, Green, TextAlignmentOptions.Center, new Vector2(0f, 32f), new Vector2(340f, 40f), true);
        Label(clear, "LabelKills", "KILLS", 16, LabelGray, TextAlignmentOptions.Center, new Vector2(-80f, -4f), new Vector2(140f, 22f));
        Label(clear, "LabelTime", "TIME", 16, LabelGray, TextAlignmentOptions.Center, new Vector2(80f, -4f), new Vector2(140f, 22f));
        popup.killsText = Label(clear, "TextKills", "0", 30, Color.white, TextAlignmentOptions.Center, new Vector2(-80f, -34f), new Vector2(140f, 36f), true);
        popup.timeText = Label(clear, "TextTime", "00:00", 30, Cyan, TextAlignmentOptions.Center, new Vector2(80f, -34f), new Vector2(140f, 36f), true);
        clear.gameObject.SetActive(false);

        // Arriba derecha: oleada y bajas
        RectTransform wave = Panel(root.transform, "PanelWave", TopRight, new Vector2(-30f, -30f), new Vector2(260f, 90f));
        Label(wave, "LabelWave", "WAVE", 18, LabelGray, TextAlignmentOptions.Center, new Vector2(-65f, 24f), new Vector2(120f, 25f));
        Label(wave, "LabelKills", "KILLS", 18, LabelGray, TextAlignmentOptions.Center, new Vector2(65f, 24f), new Vector2(120f, 25f));
        hud.waveText = Label(wave, "TextWave", "-", 46, Orange, TextAlignmentOptions.Center, new Vector2(-65f, -12f), new Vector2(120f, 55f), true);
        hud.killsText = Label(wave, "TextKills", "0", 46, Color.white, TextAlignmentOptions.Center, new Vector2(65f, -12f), new Vector2(120f, 55f), true);
        Image divider = NewImage(wave, "Divider", new Color(Cyan.r, Cyan.g, Cyan.b, 0.4f));
        SetRect(divider.rectTransform, Center, Vector2.zero, new Vector2(2f, 60f));

        // Abajo izquierda: vida y stamina
        RectTransform life = Panel(root.transform, "PanelHealth", BottomLeft, new Vector2(30f, 30f), new Vector2(420f, 130f));
        Label(life, "LabelHealth", "HEALTH", 20, LabelGray, TextAlignmentOptions.Left, new Vector2(-110f, 40f), new Vector2(180f, 30f));
        hud.healthText = Label(life, "TextHealth", "100%", 26, Green, TextAlignmentOptions.Right, new Vector2(130f, 40f), new Vector2(120f, 30f), true);
        hud.healthBar = Bar(life, "BarHealth", new Vector2(0f, 10f), new Vector2(380f, 18f), Green, out hud.healthFill);
        Label(life, "LabelStamina", "STAMINA", 18, LabelGray, TextAlignmentOptions.Left, new Vector2(-110f, -24f), new Vector2(180f, 25f));
        hud.staminaBar = Bar(life, "BarStamina", new Vector2(0f, -46f), new Vector2(380f, 10f), Cyan, out hud.staminaFill);

        // Abajo centro: casillas de armas (3: rifle, pistola, SMG)
        RectTransform weaponsPanel = Panel(root.transform, "PanelWeapons", BottomCenter, new Vector2(0f, 30f), new Vector2(430f, 80f));
        string[] defaultNames = { "1  RIFLE", "2  PISTOL", "3  SMG" };
        hud.weaponSlots = new Image[3];
        hud.weaponSlotLabels = new TMP_Text[3];
        for (int i = 0; i < 3; i++)
        {
            Image slot = NewImage(weaponsPanel, $"Weapon{i + 1}", new Color(0.05f, 0.1f, 0.15f, 0.6f));
            SetRect(slot.rectTransform, Center, new Vector2(-138f + i * 138f, 0f), new Vector2(128f, 60f));
            AddBorder(slot.gameObject);
            hud.weaponSlots[i] = slot;
            hud.weaponSlotLabels[i] = Label(slot.transform, "Text", defaultNames[i], 20, Color.white,
                                            TextAlignmentOptions.Center, Vector2.zero, new Vector2(128f, 60f));
        }

        // Abajo derecha: munición
        RectTransform ammo = Panel(root.transform, "PanelAmmo", BottomRight, new Vector2(-30f, 30f), new Vector2(380f, 130f));
        Label(ammo, "LabelAmmo", "AMMO", 18, LabelGray, TextAlignmentOptions.Left, new Vector2(-85f, 40f), new Vector2(180f, 30f));
        hud.weaponNameText = Label(ammo, "TextWeapon", "RIFLE", 22, Orange, TextAlignmentOptions.Right, new Vector2(80f, 40f), new Vector2(190f, 30f), true);
        hud.ammoText = Label(ammo, "TextAmmo", "25 / 75", 52, Orange, TextAlignmentOptions.Right, new Vector2(0f, -5f), new Vector2(340f, 60f), true);
        TextMeshProUGUI reloading = Label(ammo, "TextReloading", "RELOADING...", 20, Color.white, TextAlignmentOptions.Right,
                                          new Vector2(0f, -45f), new Vector2(340f, 30f));
        reloading.gameObject.SetActive(false);
        hud.reloadingText = reloading.gameObject;

        // Centro: mira
        Image crosshair = NewImage(root.transform, "Crosshair", Cyan);
        crosshair.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        SetRect(crosshair.rectTransform, Center, Vector2.zero, new Vector2(12f, 12f));

        // Conectar con el GameManager (se oculta en pausa)
        GameManager gameManager = Object.FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            Undo.RecordObject(gameManager, "Assign HUD");
            gameManager.hud = root;
        }

        // Deshacer con Ctrl + Z y dejarlo seleccionado
        Undo.RegisterCreatedObjectUndo(root, "Create HUD");
        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);

        Debug.Log("HUD created and connected to the GameManager.");
    }

    // Funciones de ayuda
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
    static void AddBorder(GameObject go)
    {
        Color color = new Color(Cyan.r, Cyan.g, Cyan.b, 0.5f);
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

    // Panel oscuro semitransparente con borde cian
    static RectTransform Panel(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        Image img = NewImage(parent, name, PanelColor);
        SetRect(img.rectTransform, anchor, position, size);
        AddBorder(img.gameObject);
        return img.rectTransform;
    }

    // Texto TextMeshPro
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

    // Barra (Slider de 0 a 1, sin bolita)
    static Slider Bar(Transform parent, string name, Vector2 position, Vector2 size, Color fillColor, out Image fill)
    {
        RectTransform rt = NewRect(name, parent);
        SetRect(rt, Center, position, size);

        Image background = NewImage(rt, "Background", BarBackground);
        Stretch(background.rectTransform);

        RectTransform fillArea = NewRect("Fill Area", rt);
        Stretch(fillArea);

        fill = NewImage(fillArea, "Fill", fillColor);
        Stretch(fill.rectTransform);

        Slider slider = rt.gameObject.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.transition = Selectable.Transition.None;
        slider.navigation = new Navigation { mode = Navigation.Mode.None };
        slider.interactable = false;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        return slider;
    }
}