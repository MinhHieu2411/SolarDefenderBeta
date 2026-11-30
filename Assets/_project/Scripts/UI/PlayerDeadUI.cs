using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeadUI : MonoBehaviour
{
    public static PlayerDeadUI Instance { get; set; }

    [SerializeField] GameObject _deadPanel;
    bool _deadShown;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _deadPanel.SetActive(false);
    }
    public void ShowDeadPanel()
    {
        if (_deadShown) return;
        _deadShown = true;
        _deadPanel.SetActive(true);
        GameManager.Instance?.SetPlayerDead(true);
        GameManager.Instance?.SetUIInputMode(true);
    }
    public void ReloadCurrentScene()
    {
        Time.timeScale = 1f;
        GameManager.Instance?.SetPlayerDead(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance?.SetPlayerDead(false);
        GameManager.Instance?.SetUIInputMode(true);

        SceneManager.LoadScene("MainMenu");
    }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
