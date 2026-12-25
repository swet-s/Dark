using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AllLevels : MonoBehaviour
{
    public GameObject LevelMenu;
    public GameObject ShopMenu;
    public GameObject AmmoMenu;
    public TextMeshProUGUI noMoreCoin;
    public Text money;
    public Text lives;
    public TextMeshProUGUI livesTimer;
    public TextMeshProUGUI ammoTimer;
    public Button[] levelButtons;
    [SerializeField] GameObject levelCompleteMarker;
    private int ammoCount;

    void Start ()
    {
        AudioCreater.Instance.PauseTheme(true);
        money.text = "<color=#3A6C41>M</color>  " + PlayerPrefs.GetInt("TotalCoin", 0);
        lives.text = PlayerPrefs.GetString("Lives", "OOOOO");
        ammoCount = PlayerPrefs.GetInt("TotalAmmo", 30);
        int levelReached = PlayerPrefs.GetInt("levelReached", 1); 

        if (lives.text == "")
        {
            LevelMenu.gameObject.SetActive(false);
            ShopMenu.gameObject.SetActive(true);
        }
        else if (ammoCount <= 0)
        {
            LevelMenu.gameObject.SetActive(false);
            AmmoMenu.gameObject.SetActive(true);
        }

        for (int i = 0; i < levelButtons.Length; i++)
        {
           
            ColorBlock colors = levelButtons[i].colors;
            colors.normalColor = new Color32(255, 255, 255, 0);
            colors.disabledColor = new Color32(255, 255, 255, 128);
            levelButtons[i].colors = colors;
            if (i + 1 > levelReached)
            {
                levelButtons[i].interactable = false;
                TextMeshProUGUI levelText = levelButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                levelText.gameObject.SetActive(false);
            }
            if (i < levelReached - 1)
            {
                GameObject done1 = Instantiate(levelCompleteMarker);
                done1.transform.SetParent(levelButtons[i].transform);
                done1.GetComponent<RectTransform>().localPosition = new Vector3(20, -12, 0);
                done1.GetComponent<RectTransform>().localScale = new Vector3(1, 1);
            }
        }
        
    }

    private void Update()
    {
        if (ShopMenu.activeSelf)
        {
            if (CountDown(Timer.Lives, livesTimer))
                RefillLives();
        }
        else if (AmmoMenu.activeSelf)
        {
            if (CountDown(Timer.Ammo, ammoTimer))
                RefillAmmo();
        }
    }

    /// <summary>Shows the time left. Returns true once it has run out.</summary>
    bool CountDown(string timer, TextMeshProUGUI label)
    {
        TimeSpan left = Timer.Remaining(timer);
        int seconds = (int)Math.Ceiling(left.TotalSeconds);
        label.text = $"<mspace=0.6em>{seconds / 60:00}</mspace>:<mspace=0.6em>{seconds % 60:00}</mspace>";
        return left == TimeSpan.Zero;
    }

    public void BuyLives()
    {
        if (Pay(100, ShopMenu))
            RefillLives();
    }

    public void BuyAmmo()
    {
        if (Pay(30, AmmoMenu))
            RefillAmmo();
    }

    /// <summary>Takes the coins, or shows a warning on the menu if there aren't enough.</summary>
    bool Pay(int price, GameObject menu)
    {
        int coin = PlayerPrefs.GetInt("TotalCoin", 0);
        if (coin < price)
        {
            TextMeshProUGUI warningClone = Instantiate(noMoreCoin);
            UIMethods.PositionUI(warningClone.GetComponent<RectTransform>(), noMoreCoin.GetComponent<RectTransform>(), menu);
            warningClone.gameObject.SetActive(true);
            Destroy(warningClone.gameObject, 2.5f);
            return false;
        }

        coin -= price;
        PlayerPrefs.SetInt("TotalCoin", coin);
        money.text = "<color=#3A6C41>M</color>  " + coin;
        return true;
    }

    void RefillLives()
    {
        PlayerPrefs.SetString("Lives", "OOOOO");
        PlayerPrefs.SetInt("Health", 100);
        lives.text = "OOOOO";

        FindAnyObjectByType<FadeTrigger>().Fade();
        ShopMenu.SetActive(false);
        if (ammoCount <= 0)
            AmmoMenu.SetActive(true);
        else
            LevelMenu.SetActive(true);
    }

    void RefillAmmo()
    {
        ammoCount = 30;
        PlayerPrefs.SetInt("TotalAmmo", ammoCount);

        FindAnyObjectByType<FadeTrigger>().Fade();
        AmmoMenu.SetActive(false);
        LevelMenu.SetActive(true);
    }

    public void BacktoMenu()
    {
        SceneManager.LoadScene(SceneIndex.Menu);
    }
    public void Quitgame()
    {
        Application.Quit();
    }
    public void Level(int levelindex)
    {
        SceneManager.LoadScene(levelindex + SceneIndex.LevelOffset);
        AudioCreater theme2 = AudioCreater.Instance;
        if (theme2)
        {
            theme2.PlayTheme2();
        }
    }
}
