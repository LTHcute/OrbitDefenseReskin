using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UniPay;
public class bl_GameManager : Singleton<bl_GameManager>
{
    [HideInInspector] public bool isPlaying = false;

    [Header("References")]
    [SerializeField] private Animator MainAnim;
    [SerializeField] private Image AudioIconImage;
    [SerializeField] private Sprite AudioOnSprite;
    [SerializeField] private Sprite AudioOffSprite;
    [SerializeField] private Animator GameOverAnim;
    [SerializeField] private GameObject PlayButton;
    [SerializeField] private Button[] PlayServiceButtons;
    [SerializeField] private GameObject[] ExtraDefenses;
    public GameObject mainMenu;
    public AudioClip backgroundMusicClip;
    public GameObject canvasPlayer;
    public Transform FloatingParent;
    public TextMeshProUGUI playCount;
    public GameObject notifications;
    public GameObject store;
    public AudioSource audioSource;
    public AudioClip audioGameOver;
  
    [Header("Backgrounds")]
    [SerializeField] private SpriteRenderer BackgroundRender;
    [SerializeField] private Color[] BackgroundsColors;

    private bool audioOn = true;

    void Start()
    {

        playCount.text = DBManager.GetCurrency("energy").ToString();
        LoadSettings();
        foreach (Button b in PlayServiceButtons)
        {
            b.interactable = false;
            Image[] imgs = b.GetComponentsInChildren<Image>();
            imgs[1].color = b.colors.disabledColor;
        }
     //   ChangeBackground();
    }


    void Update()
    {
        playCount.text = DBManager.GetCurrency("energy").ToString();
    }
    void LoadSettings()
    {
        //audioOn = bl_Utils.PlayerPrefsX.GetBool(KeyMaster.AudioEnable, true);
        //AudioIconImage.sprite = (audioOn) ? AudioOnSprite : AudioOffSprite;
        //AudioListener.pause = !audioOn;

        MainAnim.gameObject.SetActive(true);
      //  MainAnim.SetBool("show", true);
    }

    public void Share()
    {
        StartCoroutine(bl_LovattoMobileUtils.TakeScreenShotAndShare(0));
    }

    public void OnGameOver()
    {
        Debug.Log("Thua");
        audioSource.clip = audioGameOver;
        audioSource.Play();
        audioSource.loop = false;
        isPlaying = false;
        PlayButton.SetActive(false);
        MainAnim.gameObject.SetActive(true);
        MainAnim.SetBool("show", true);
        GameOverAnim.gameObject.SetActive(true);
        GameOverAnim.SetBool("show", true);
        mainMenu.gameObject.SetActive(false);
        canvasPlayer.gameObject.SetActive(false);
        bl_SpawnerManager.Instance.HideAll();
        bl_ScoreManager.Instance.Reset();
    }
    public void ShowNotification( float duration = 0.1f)
    {
        StartCoroutine(ShowAndHide(0.1f));
    }

    private IEnumerator ShowAndHide(float duration)
    {

        notifications.SetActive(true);
        yield return new WaitForSeconds(1f);
        notifications.SetActive(false);
    }
    public void PlayServiceLogin()
    {
        foreach (Button b in PlayServiceButtons)
        {
            b.interactable = true;
            Image[] imgs = b.GetComponentsInChildren<Image>();
            imgs[1].color = b.colors.normalColor;
        }
    }


    public void OpenStore()
    {
        store.SetActive(true);
    }

    public void TryAgain()
    {
      
        int times = DBManager.GetCurrency("energy");
        if (times <= 0)
        {
            ShowNotification(1f);
            return;
        }
        audioSource.clip = backgroundMusicClip;
        audioSource.Play();
        audioSource.loop = true;
        DBManager.SetCurrency("energy",times -1);
        if (isPlaying) return;
        canvasPlayer.gameObject.SetActive(true);
        StartCoroutine(WaitAndRestart());
    }
    private IEnumerator WaitAndRestart()
    {
        bl_TimeManager.Instance.SetSlowMotion(false);
        MainAnim.SetBool("show", false);
        StartCoroutine(bl_Utils.AnimatorUtils.WaitAnimationLenghtForDesactive(MainAnim));

        GameOverAnim.SetBool("show", false);
        StartCoroutine(bl_Utils.AnimatorUtils.WaitAnimationLenghtForDesactive(GameOverAnim));

        // ⏳ Chờ 1.5 giây (bạn có thể đổi thành 1.0f hoặc lâu hơn tùy ý)
        yield return new WaitForSeconds(1.5f);

        bl_Planet.Instance.Reset();
        bl_SpawnerManager.Instance.Spawn();

        foreach (GameObject g in ExtraDefenses)
        {
            g.SetActive(true);
        }

        isPlaying = true;
    }


    void ChangeBackground()
    {
        BackgroundRender.color = BackgroundsColors[Random.Range(0, BackgroundsColors.Length)];
    }

    public void StartGame()
    {
        isPlaying = true;
    }

    public void SwitchAudio()
    {
        audioOn = !audioOn;
        AudioIconImage.sprite = (audioOn) ? AudioOnSprite : AudioOffSprite;
        AudioListener.pause = !audioOn;
        bl_Utils.PlayerPrefsX.SetBool(KeyMaster.AudioEnable, audioOn);
    }

    public static bl_GameManager Instance
    {
        get { return ((bl_GameManager)mInstance); }
        set { mInstance = value; }
    }
}
