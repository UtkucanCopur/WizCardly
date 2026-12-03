using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class PlayerStatManager : MonoBehaviour, IDamageable
{
    [SerializeField] private PlayerData playerData;
    [SerializeField] private Camera cam;
    [SerializeField] private Volume volume;
    [SerializeField] private Vignette vignette;

    private void OnEnable()
    {
        GameEvents.OnLowEnemyDeath += GainExp;
    }

    private void OnDisable()
    {
        GameEvents.OnLowEnemyDeath -= GainExp;
    }


    private void Awake()
    {
        playerData.health = playerData.maxHealth;
        if (cam == null) 
            cam = Camera.main;
        volume.profile.TryGet(out vignette);
        GameEvents.PlayerGetHit(playerData.maxHealth);
        playerData.health = playerData.maxHealth;
        playerData.exp = 0;
        playerData.expMultiplier = 1f;
        GameEvents.ExpChanged(0);
        
    }



    public void TakeDamage(float damage)
    {
        playerData.health -= damage;
        playerData.health = Mathf.Clamp(playerData.health, 0f, playerData.maxHealth);
        GameEvents.PlayerGetHit(playerData.health / playerData.maxHealth);
        if (playerData.health <= 0f) 
            SceneManager.LoadScene(0);
    }


    
    public void ChangeSpeedValue(float amount, bool isPositive)
    {
        if (playerData.speed <= 0) return;

        if (isPositive)
            playerData.speed = playerData.speed + amount;
        else
            playerData.speed = playerData.speed - amount;

        playerData.speed = Mathf.Clamp(playerData.speed, 2f, 10f);

    }

    private void GainExp(float amount)
    {
        playerData.exp += amount * playerData.expMultiplier;
        GameEvents.ExpChanged(playerData.exp);
        CheckExp();
    }
    private void CheckExp()
    {
        if (playerData.exp >= playerData.maxExp)
        {
            GameEvents.LevelUp();
            GameEvents.ExpChanged(0);
            playerData.exp = 0;
            playerData.maxExp += 20;
        }
    }

    public void ChangeVisual()
    {
        vignette.intensity.value = 0.55f;
        Invoke("ResetVisual", 2f);
        //create vignette effect
    }

    public void ResetVisual()
    {
        vignette.intensity.value = 0f;
    }

    public void ChangeExpValue(float amount)
    {
        playerData.exp -= amount;
        playerData.exp = Mathf.Clamp(playerData.exp,0,playerData.maxExp);
        //Add or remove exp 
    }

    public void ChangeDamageValue(float amount, bool isPositive)
    {
        if (isPositive)
            playerData.damage += amount;
        else
            playerData.damage -= amount;

        playerData.damage = Mathf.Clamp(playerData.damage, 0, 9999);
        //Increase or decrease damage value
    }


}
