using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseScreen : MonoBehaviour
{
    [Tooltip("Pause when the game loses focus, such as a call or an app switch.")]
    [SerializeField] private bool pauseOnFocusLoss = true;
    [SerializeField] private float fontSize = 52f;
    [SerializeField] private Vector2 pauseButtonOffset = new Vector2(40f, -190f);
    [SerializeField] private Color buttonColor = new Color(0.25f, 0.12f, 0.08f, 0.95f);

    private Crowd crowd;
    private PlayerRunner runner;
    private GameObject panel;
    private GameObject pauseButton;
    private bool paused;
    private bool won;

    private bool RunEnded => won || (crowd != null && crowd.IsDefeated);

    private void OnEnable()
    {
        Boss.GuardianDefeated += HandleGuardianDefeated;
    }

    private void OnDisable()
    {
        Boss.GuardianDefeated -= HandleGuardianDefeated;
    }

    private void HandleGuardianDefeated()
    {
        won = true;
    }

    private void Start()
    {
        crowd = FindFirstObjectByType<Crowd>();
        if (crowd != null) runner = crowd.GetComponent<PlayerRunner>();

        EnsureEventSystem();
        BuildScreen();
    }

    private void Update()
    {
        pauseButton.SetActive(!paused && !RunEnded);

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (paused) Resume();
            else Pause();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && pauseOnFocusLoss) Pause();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused) Pause();
    }

    private void OnDestroy()
    {
        if (paused) Time.timeScale = 1f;
    }

    private void Pause()
    {
        if (panel == null || paused || RunEnded) return;

        // Time is already stopped when the upgrade cards are open.
        if (Time.timeScale == 0f) return;

        paused = true;
        if (runner != null) runner.enabled = false;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Resume()
    {
        if (!paused) return;

        paused = false;
        if (runner != null) runner.enabled = true;
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }

    private void BuildScreen()
    {
        GameObject canvasObject = new GameObject("PauseCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        Button pause = CreateButton(canvasObject.transform, "II", Vector2.zero, new Vector2(110f, 110f));
        pause.onClick.AddListener(Pause);
        pauseButton = pause.gameObject;

        RectTransform pauseRect = (RectTransform)pauseButton.transform;
        pauseRect.anchorMin = new Vector2(0f, 1f);
        pauseRect.anchorMax = new Vector2(0f, 1f);
        pauseRect.pivot = new Vector2(0f, 1f);
        pauseRect.anchoredPosition = pauseButtonOffset;

        panel = new GameObject("PausePanel");
        panel.transform.SetParent(canvasObject.transform, false);

        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.75f);
        RectTransform panelRect = dim.rectTransform;
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        CreateLabel(panel.transform, "Paused", new Vector2(0f, 400f), new Vector2(900f, 160f), fontSize * 1.6f);

        Button resume = CreateButton(panel.transform, "Resume", new Vector2(0f, 100f), new Vector2(700f, 200f));
        resume.onClick.AddListener(Resume);

        Button restart = CreateButton(panel.transform, "Restart", new Vector2(0f, -300f), new Vector2(700f, 200f));
        restart.onClick.AddListener(Restart);

        panel.SetActive(false);
    }

    private Button CreateButton(Transform parent, string content, Vector2 position, Vector2 size)
    {
        GameObject buttonObject = new GameObject(content + "Button");
        buttonObject.transform.SetParent(parent, false);

        Image background = buttonObject.AddComponent<Image>();
        background.color = buttonColor;
        background.rectTransform.sizeDelta = size;
        background.rectTransform.anchoredPosition = position;

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = background;
        button.navigation = new Navigation { mode = Navigation.Mode.None };

        CreateLabel(buttonObject.transform, content, Vector2.zero, size, fontSize);
        return button;
    }

    private void CreateLabel(Transform parent, string content, Vector2 position, Vector2 size, float labelSize)
    {
        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(parent, false);

        TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
        label.text = content;
        label.fontSize = labelSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;

        label.rectTransform.sizeDelta = size;
        label.rectTransform.anchoredPosition = position;
    }
}
