using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class GestionRes : MonoBehaviour
{
    private int pognon = 0;

    public Player Joueur;

    [SerializeField] private TextMeshProUGUI affpognon;
    
    private Collider maCible;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        affpognon =  GetComponentInChildren<TextMeshProUGUI>();
    }

  
    // Update is called once per frame
    
    void Update()
    {
        print(Joueur);
        print(affpognon);
        affpognon.text = Joueur.PlayerGold.ToString();
    }
}
