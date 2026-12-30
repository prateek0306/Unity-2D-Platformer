
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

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
    [SerializeField]
    private Vector3 hiddenScale =
        new Vector3(0.8f, 0.8f, 0.8f);
    [SerializeField] private GameObject blurOverlay;

    private bool isPaused = false;
    private Coroutine pauseAnimation;

    private void Awake()
    {
        Time.timeScale = 1f;
    }


    private void Start()
    {
        // Initial UI state
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (blurOverlay != null)
            blurOverlay.SetActive(false);

        if (mainButtons != null)
            mainButtons.SetActive(true);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Load saved audio settings
        float musicVol = PlayerPrefs.GetFloat("MusicVol", 0.8f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVol", 0.8f);

        // Apply volume to AudioSources
        if (musicSource != null)
            musicSource.volume = musicVol;

        if (sfxSource != null)
            sfxSource.volume = sfxVol;

        // Update sliders without triggering their callbacks
        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(musicVol);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(sfxVol);

        // Pause animation setup
        if (pauseCanvasGroup != null)
        {
            pauseCanvasGroup.alpha = 1f;
            pauseCanvasGroup.interactable = true;
            pauseCanvasGroup.blocksRaycasts = true;
        }

        // Diagnostics
        Debug.Log("Saved Music Volume: " + musicVol);
        Debug.Log("Saved SFX Volume: " + sfxVol);

        if (musicSlider != null)
            Debug.Log("Music Slider Max: " + musicSlider.maxValue);

        if (sfxSlider != null)
            Debug.Log("SFX Slider Max: " + sfxSlider.maxValue);

        Debug.Log("Music loaded: " + musicVol);
        Debug.Log("Music slider value: " + musicSlider.value);

        Debug.Log("SFX loaded: " + sfxVol);
        Debug.Log("SFX slider value: " + sfxSlider.value);
    }


    private void Update()
    {
        // New Input System
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (isPaused)
            return;

        isPaused = true;

        if (blurOverlay != null)
            blurOverlay.SetActive(true);

        if (pausePanel != null)
            pausePanel.SetActive(true);

        if (mainButtons != null)
            mainButtons.SetActive(true);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseCanvasGroup != null)
        {
            pauseCanvasGroup.alpha = 0f;
            pauseCanvasGroup.interactable = true;
            pauseCanvasGroup.blocksRaycasts = true;
        }

        if (pausePanel != null)
            pausePanel.transform.localScale = hiddenScale;

        Time.timeScale = 0f;

        StartPauseAnimation(true);
    }

    public void Resume()
    {
        if (!isPaused)
            return;

        isPaused = false;

        Time.timeScale = 1f;

        if (blurOverlay != null)
            blurOverlay.SetActive(false);

        if (pauseCanvasGroup != null)
        {
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
        }

        StartPauseAnimation(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        isPaused = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void OpenSettings()
    {
        if (mainButtons != null)
            mainButtons.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (mainButtons != null)
            mainButtons.SetActive(true);
    }

    public void SetMusicVolume(float value)
    {
        if (musicSource != null)
            musicSource.volume = value;

        PlayerPrefs.SetFloat("MusicVol", value);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float value)
    {
        if (sfxSource != null)
            sfxSource.volume = value;

        PlayerPrefs.SetFloat("SFXVol", value);
        PlayerPrefs.Save();
    }

    private void StartPauseAnimation(bool show)
    {
        if (pauseAnimation != null)
            StopCoroutine(pauseAnimation);

        pauseAnimation = StartCoroutine(AnimatePause(show));
    }

    private IEnumerator AnimatePause(bool show)
    {
        if (pausePanel == null || pauseCanvasGroup == null)
            yield break;

        float time = 0f;

        float startAlpha = pauseCanvasGroup.alpha;
        float endAlpha = show ? 1f : 0f;

        Vector3 startScale = pausePanel.transform.localScale;
        Vector3 endScale = show ? Vector3.one : hiddenScale;

        if (animationDuration <= 0f)
        {
            pauseCanvasGroup.alpha = endAlpha;
            pausePanel.transform.localScale = endScale;
        }
        else
        {
            while (time < animationDuration)
            {
                time += Time.unscaledDeltaTime;

                float t = Mathf.Clamp01(
                    time / animationDuration
                );

                pauseCanvasGroup.alpha = Mathf.Lerp(
                    startAlpha,
                    endAlpha,
                    t
                );

                pausePanel.transform.localScale = Vector3.Lerp(
                    startScale,
                    endScale,
                    t
                );

                yield return null;
            }

            pauseCanvasGroup.alpha = endAlpha;
            pausePanel.transform.localScale = endScale;
        }

        if (!show)
            pausePanel.SetActive(false);

        pauseAnimation = null;
    }

    private void OnDestroy()
    {
        // Prevent the game from remaining paused
        if (isPaused)
            Time.timeScale = 1f;
    }
}
