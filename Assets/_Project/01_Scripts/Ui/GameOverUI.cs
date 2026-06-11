using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("UI Panel Reference")]
    [SerializeField] private GameObject gameOverPanel; 

    [Header("Buttons")]
    [SerializeField] private UnityEngine.UI.Button restartButton;
    [SerializeField] private UnityEngine.UI.Button menuButton;

    private void Awake()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // 버튼 리스너 등록
        if (restartButton != null) restartButton.onClick.AddListener(RestartGame);
        if (menuButton != null) menuButton.onClick.AddListener(GoToMenu);
    }

    private void OnEnable()
    {
        PlayerStateManager.OnPlayerDead += ShowGameOverUI;
    }

    private void OnDisable()
    {
        PlayerStateManager.OnPlayerDead -= ShowGameOverUI;
    }

    private void ShowGameOverUI()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        Time.timeScale = 0f;
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        //메인 메뉴 씬 호출 자리
        
        Debug.Log("메인 메뉴로 이동 시도");
    }
}
