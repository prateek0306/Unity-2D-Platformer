using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject mainButtons;
    [SerializeField] private GameObject settingsPanel;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Pause Animation")]
    [SerializeField] private CanvasGroup pauseCanvasGroup;
    [SerializeField] private float animationDuration = 0.25f;
    [SerializeField] private Vector3 hiddenScale = new Vector3(0.8f, 0.8f, 0.8f);
    [SerializeField] private GameObject blurOverlay;

    private bool isPaused = false;

    private void Awake()
    {
        var managers = FindObjectsByType<PauseManager>(FindObjectsSortMode.None);
        if (managers.Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        pausePanel.SetActive(false);
        mainButtons.SetActive(true);
        settingsPanel.SetActive(false);

        float musicVol = PlayerPrefs.GetFloat("MusicVol", 0.8f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVol", 0.8f);

        if (musicSource) musicSource.volume = musicVol;
        if (sfxSource) sfxSource.volume = sfxVol;

        if (musicSlider) musicSlider.value = musicVol;
        if (sfxSlider) sfxSlider.value = sfxVol;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!musicSource)
            musicSource = FindFirstObjectByType<AudioSource>();

        if (!sfxSource)
            sfxSource = FindFirstObjectByType<AudioSource>();

        float musicVol = PlayerPrefs.GetFloat("MusicVol", 0.8f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVol", 0.8f);

        if (musicSource) musicSource.volume = musicVol;
        if (sfxSource) sfxSource.volume = sfxVol;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        blurOverlay.SetActive(true);
        pausePanel.SetActive(true);

        pausePanel.transform.localScale = hiddenScale;
        pauseCanvasGroup.alpha = 0f;

        StartCoroutine(AnimatePause(true));

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Resume()
    {
        blurOverlay.SetActive(false);
        StartCoroutine(AnimatePause(false));

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OpenSettings()
    {
        mainButtons.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainButtons.SetActive(true);
    }

    public void SetMusicVolume(float value)
    {
        if (musicSource) musicSource.volume = value;
        PlayerPrefs.SetFloat("MusicVol", value);
    }

    public void SetSFXVolume(float value)
    {
        if (sfxSource) sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVol", value);
    }

    private System.Collections.IEnumerator AnimatePause(bool show)
    {
        float time = 0f;
        float startAlpha = pauseCanvasGroup.alpha;
        float endAlpha = show ? 1f : 0f;

        Vector3 startScale = pausePanel.transform.localScale;
        Vector3 endScale = show ? Vector3.one : hiddenScale;

        while (time < animationDuration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / animationDuration;

            pauseCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            pausePanel.transform.localScale = Vector3.Lerp(startScale, endScale, t);

            yield return null;
        }

        pauseCanvasGroup.alpha = endAlpha;
        pausePanel.transform.localScale = endScale;

        if (!show)
            pausePanel.SetActive(false);
    }
}
