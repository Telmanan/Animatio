using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class MonsterAnimation : MonoBehaviour
{
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        EnsureUi();
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.spaceKey.wasPressedThisFrame) Jump();
        if (Keyboard.current.hKey.wasPressedThisFrame) Hit();
    }

    public void Jump() => PlayTrigger("Jump", "Hit");
    public void Hit() => PlayTrigger("Hit", "Jump");

    void PlayTrigger(string trigger, string other)
    {
        if (animator == null) return;
        animator.ResetTrigger(other);
        animator.SetTrigger(trigger);
    }

    void EnsureUi()
    {
        EventSystem eventSystem = FindAnyObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var esGo = new GameObject("EventSystem");
            eventSystem = esGo.AddComponent<EventSystem>();
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
        {
            StandaloneInputModule oldModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (oldModule != null) Destroy(oldModule);
            eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        if (GameObject.Find("MonsterButtons") != null) return;

        var canvasGo = new GameObject("MonsterButtons");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        CreateButton(canvasGo.transform, "Jump", new Vector2(-90, 50), Jump);
        CreateButton(canvasGo.transform, "Hit", new Vector2(90, 50), Hit);
    }

    static void CreateButton(Transform parent, string label, Vector2 anchoredPos, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(label + "Button");
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(160, 52);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;

        var image = go.AddComponent<Image>();
        image.color = new Color(0.18f, 0.18f, 0.22f, 0.92f);

        var button = go.AddComponent<Button>();
        button.onClick.AddListener(action);

        var textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var textRt = textGo.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = textRt.offsetMax = Vector2.zero;

        var text = textGo.AddComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontSize = 24;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null)
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
