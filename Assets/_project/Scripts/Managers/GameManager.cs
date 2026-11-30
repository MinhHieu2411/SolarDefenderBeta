using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Pause Menu")] [SerializeField] GameObject _pauseMenu;
    bool ShouldQuitGame=>Input.GetKeyUp(KeyCode.Escape);
    bool _uiInputMode;
    bool _isPaused;
    bool _isPlayerDead;
    public bool IsPaused => _isPaused;

    public bool IsPlayerDead => _isPlayerDead;
    void Awake()
    {
        Application.targetFrameRate = 120;
        QualitySettings.vSyncCount = 0;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Application.targetFrameRate = 120;
        QualitySettings.vSyncCount = 0;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        if (_pauseMenu != null)
        {
            _pauseMenu.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (ShouldQuitGame)
        {
            TogglePause();
        }
        if (!_uiInputMode && Input.GetKeyDown(KeyCode.C))
        {
            Cursor.visible = !Cursor.visible;
            Cursor.lockState = Cursor.visible? CursorLockMode.None : CursorLockMode.Confined;
        }
    }
    public void SetUIInputMode(bool enabled)
    {
        _uiInputMode = enabled;

        if (enabled)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
        }

        //Debug.Log($"UI Mode: {_uiInputMode} | " +$"Cursor Visible: {Cursor.visible} | " +$"Lock: {Cursor.lockState}");
    }

    public void InCombat(bool inCombat)
    {
        if (inCombat)
        {
            MusicManager.Instance.PlayCombatMusic();
        }
        else
        {
            MusicManager.Instance.PlayPatrolMusic();
        }
    }
    public void ShowPause()
    {
        _pauseMenu.SetActive(true);
    }

    public void HidePause()
    {
        _pauseMenu.SetActive(false);
    }
    private void TogglePause()
    {
        if (MissionManager.Instance != null && MissionManager.Instance.IsGameplayInputBlocked) return;
        if (_isPlayerDead) return;

        if (_isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (_isPaused || _isPlayerDead) return;
        if (MissionManager.Instance != null && MissionManager.Instance.IsGameplayInputBlocked) return;
        _isPaused = true;
        Time.timeScale = 0f;

        if (_pauseMenu != null) _pauseMenu.SetActive(true);

        SetUIInputMode(true);
    }

    public void ResumeGame()
    {
        if (!_isPaused) return;
        _isPaused = false;

        if (_pauseMenu != null) _pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        SetUIInputMode(false);
    }
    public void QuitToMainMenu()
    {
        _isPaused = false;
        Time.timeScale = 1f;

        if (_pauseMenu != null) _pauseMenu.SetActive(false);
        SetUIInputMode(true);
        SceneLoader.LoadScene("MainMenu");
    }
    public void SetPlayerDead(bool isDead)
    {
        _isPlayerDead = isDead;
        if (isDead)
        {
            _isPaused = false;
            HidePause();
        }
    }
    /*
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        //handle WebGL
        Application.Quit();
#endif
    }*/
}
