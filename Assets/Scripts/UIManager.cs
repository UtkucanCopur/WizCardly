using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private Button[] powerUpButtons;
    [SerializeField] private TextMeshProUGUI[] powerUpInfo;
    [SerializeField] private Image[] powerUpImages;
    [SerializeField] private PowerUpData[] powerUps;
    [SerializeField] private string[] currentPowerUps;
    [SerializeField] private GameObject mageEffect;
    [SerializeField] private PlayerData playerData;

    //UI
    [SerializeField] private Image healthBar;
    [SerializeField] private Image expBar;



    private void OnEnable()
    {
        GameEvents.OnLevelUp += OpenLevelUpPanel;
        GameEvents.OnLevelUp += ButtonFrameSelector;
        GameEvents.OnButtonSelected += GetPowerUpName;
        GameEvents.OnMageEffectActive += OpenMageEffect;
        GameEvents.OnPlayerGetHit += ChangeHealthBarValue;
        GameEvents.OnExpChanged += ChangeExpBarValue;
        GameEvents.OnLevelUp += ExpBarZero;
    }

    private void OnDisable()
    {
        GameEvents.OnMageEffectActive -= OpenMageEffect;
        GameEvents.OnLevelUp -= OpenLevelUpPanel;
        GameEvents.OnLevelUp -= ButtonFrameSelector;
        GameEvents.OnButtonSelected -= GetPowerUpName;
        GameEvents.OnPlayerGetHit -= ChangeHealthBarValue;
        GameEvents.OnExpChanged -= ChangeExpBarValue;
        GameEvents.OnLevelUp -= ExpBarZero;
    }

    private void Awake()
    {
        expBar.fillAmount = 0f;
    }


    private void ChangeHealthBarValue(float amount)
    {
        
        healthBar.fillAmount = amount;
    }

    private void ExpBarZero()
    {
        playerData.exp = 0;
        expBar.fillAmount = 0f;
    }

    private void ChangeExpBarValue(float amount)
    {
        playerData.exp += amount;

        playerData.exp = Mathf.Clamp(
            playerData.exp,
            0,
            playerData.maxExp
        );

        expBar.fillAmount = playerData.exp / playerData.maxExp;
    }

    private void OpenMageEffect()
    {
        mageEffect.SetActive(true);
        Invoke("CloseMageEffect", .3f);
    }
    private void CloseMageEffect() => mageEffect.SetActive(false);

    

    private void OpenLevelUpPanel()
    {
        Invoke("UnlockCursor", 1f);
        
        levelUpPanel.SetActive(true);
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        Time.timeScale = 0f;

    }

    private void ButtonFrameSelector()
    {
        int rand;
        for (int i = 0; i < 3; i++)
        {
            rand = UnityEngine.Random.Range(0, powerUps.Length);
            powerUpButtons[i].image.sprite = powerUps[rand].Frame;
            powerUpInfo[i].text = powerUps[rand].PowerUpInfo;
            powerUpImages[i].sprite = powerUps[rand].PowerUpImage;
            currentPowerUps[i] = powerUps[rand].methodName;

        }
    }

    public void GetPowerUpName(int index)
    {
        string selectedPowerUp = currentPowerUps[index];
        GameEvents.PowerUpSelected(selectedPowerUp);
    }

    


    


}
