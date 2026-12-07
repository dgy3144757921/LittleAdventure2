using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject PausePanel;
    public GameObject GameOverPanel;
    public GameObject GameWinPanel;

    public Button ResumeButton;
    public Button MainMenuButton;
    public Button RestartButton;
    public Button QuitButton;

    public Slider hpSlider;
    public TMP_Text coinText;

    public float durationTime = 1f;
    public float eps = 1e-6f;

    public bool isWin = false;
    public bool isGameOver = false;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    // Start is called before the first frame update
    void Start()
    {
        UpdateHp();
        UpdateCoins();

        ResumeButton.onClick.AddListener(() =>
        {
            ResumeGame();
        });
        RestartButton.onClick.AddListener(() =>
        {
            RestartGame();
        });
        MainMenuButton.onClick.AddListener(() =>
        {
            GoMainMenu();
        });
        QuitButton.onClick.AddListener(() =>
        {
            QuitGame();
        });
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame();
        }
    }
    //暂停游戏
    public void PauseGame()
    {
        CanvasGroup cg = PausePanel.GetComponent<CanvasGroup>();
        cg.alpha = 1;
        cg.blocksRaycasts = true;
        cg.interactable = true;
        Time.timeScale = 0;
    }

    //继续游戏
    public void ResumeGame()
    {
        CanvasGroup cg = PausePanel.GetComponent<CanvasGroup>();
        cg.alpha = 0;
        cg.blocksRaycasts = false;
        cg.interactable = false;
        Time.timeScale = 1;
    }

    //回到主菜单
    public void GoMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    //退出游戏
    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    //重新游戏 
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    //游戏胜利
    public void Win()
    {
        if (isWin) { return; }
        isWin = true;
        StartCoroutine(FadeIn(GameWinPanel.GetComponent<CanvasGroup>()));
        StartCoroutine(ReturnMainMenu());
    }

    //游戏失败
    public void GameOver()
    {
        if (isGameOver) { return; }
        isGameOver = true;
        StartCoroutine(FadeIn(GameOverPanel.GetComponent<CanvasGroup>()));
        StartCoroutine(ReturnMainMenu());
    }

    //失败/胜利UI渐显协程
    private IEnumerator FadeIn(CanvasGroup cg)
    {
        float timer = 0f;
        cg.alpha = 0f;

        while (timer < durationTime - eps)
        {
            timer += Time.unscaledDeltaTime;        // 用未缩放时间，暂停时也能走完
            cg.alpha = Mathf.Clamp01(timer / durationTime);
            yield return null;
        }

        cg.alpha = 1f;                              // 确保最终完全不透明
        cg.blocksRaycasts = true;                   // 渐显结束后再允许点击
        cg.interactable = true;
    }

    //失败/胜利后延迟回到主菜单
    private IEnumerator ReturnMainMenu()
    {
        float timer = 0f;
        float WaitTime = 3f;

        while (timer < WaitTime - eps)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        GoMainMenu();
    }

    //更新血条
    public void UpdateHp()
    {
        GameManager.Instance.hpSlider.value = Player.Instance.hp / Player.Instance.maxHp;
    }

    //更新金币
    public void UpdateCoins()
    {
        GameManager.Instance.coinText.text = Player.Instance.coins.ToString();
    }
}
