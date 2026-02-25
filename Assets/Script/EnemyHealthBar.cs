using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Ennemy targetEnnemy; // Ennemi à suivre
    public Image healthBarFill; // Image de la barre de vie
    public Vector3 offset = new Vector3(0, 2, 0); // Position au-dessus de l'ennemi

    void Update()
    {
        if (targetEnnemy != null && targetEnnemy.bAlive)
        {
            // Mettre à jour la position du HUD
            transform.position = targetEnnemy.transform.position + offset;

            // Mettre à jour la barre de vie
            float fillAmount = targetEnnemy.VisibleLife / 100f; // Normalisation (0 → 1)
            healthBarFill.fillAmount = Mathf.Clamp01(fillAmount);
        }
        else
        {
            // Si l'ennemi est mort ou inexistant, désactiver le HUD
            gameObject.SetActive(false);
        }
    }
}