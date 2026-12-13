using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Adds touch controls to every gameplay scene at runtime, so scenes stay untouched.
public class MobileBootstrap : MonoBehaviour
{
    GameControllerScript gc;
    GameObject rig, actions, paused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        SceneManager.sceneLoaded += (scene, mode) =>
        {
            MobileInput.Reset();
            var controller = FindObjectOfType<GameControllerScript>();
            if (controller != null) new GameObject("Mobile Controls").AddComponent<MobileBootstrap>().Setup(controller);
        };
    }

    void Setup(GameControllerScript controller)
    {
        gc = controller;
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        rig = Instantiate(Resources.Load<GameObject>("CF2-Rig"));
        foreach (var image in rig.GetComponentsInChildren<ItemImageScript>(true)) image.gs = gc;

        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 450);
        scaler.matchWidthOrHeight = 1f;
        gameObject.AddComponent<GraphicRaycaster>();

        actions = Group("Actions");
        Button(actions, "USE", new Vector2(1, 0), new Vector2(-60, 150),
            () => { MobileInput.useHeld = true; MobileInput.useDownFrame = Time.frameCount + 1; },
            () => { MobileInput.useHeld = false; MobileInput.useUpFrame = Time.frameCount + 1; });
        if (FindObjectOfType<PlayerShieldScript>() != null)
            Button(actions, "SHIELD", new Vector2(1, 0), new Vector2(-150, 150),
                () => MobileInput.shieldFrame = Time.frameCount + 1, null);

        paused = Group("Paused");
        Button(paused, "RESUME", new Vector2(0.5f, 0), new Vector2(-60, 50), () => gc.UnpauseGame(), null);
        Button(paused, "QUIT", new Vector2(0.5f, 0), new Vector2(60, 50),
            () => gc.SendMessage("ExitGame"), null);
    }

    void Update()
    {
        if (gc == null) return;
        bool playing = Time.timeScale > 0f;
        rig.SetActive(playing);
        actions.SetActive(playing);
        paused.SetActive(gc.IsPaused);
    }

    GameObject Group(string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(transform, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    void Button(GameObject parent, string label, Vector2 anchor, Vector2 position, Action down, Action up)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(EventTrigger));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent.transform, false);
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(78, 60);
        go.GetComponent<Image>().color = new Color(0, 0, 0, 0.55f);

        var text = new GameObject("Text", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        text.transform.SetParent(rt, false);
        text.rectTransform.sizeDelta = rt.sizeDelta;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = 18;
        text.color = Color.white;
        text.raycastTarget = false;

        var trigger = go.GetComponent<EventTrigger>();
        Add(trigger, EventTriggerType.PointerDown, down);
        if (up != null) Add(trigger, EventTriggerType.PointerUp, up);
    }

    static void Add(EventTrigger trigger, EventTriggerType type, Action action)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }
}
