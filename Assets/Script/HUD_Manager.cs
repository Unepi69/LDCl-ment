using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class HUD_Manager : MonoBehaviour
{
    public static HUD_Manager HUD_ManagerInstance;

    public Player player;
    public Image healthFill;
    public Image manaFill;

    void Awake()
    {
        HUD_ManagerInstance = this; // <- ici on initialise l’instance
    }

    void Start()
    {
        if(player == null)
            player = FindObjectOfType<Player>();

        if (healthFill != null)
            healthFill.fillAmount = player.Life / player.LifeMax;

        if (manaFill != null)
            manaFill.fillAmount = player.Mana / player.ManaMax;
    }

    void Update()
    {
        if (healthFill != null)
            healthFill.fillAmount = player.Life / player.LifeMax;

        if (manaFill != null)
            manaFill.fillAmount = player.Mana / player.ManaMax;
    }

    public void UpdateManaBar(float currentMana, float maxMana)
    {
        if (manaFill != null)
            manaFill.fillAmount = currentMana / maxMana;
    }
}


