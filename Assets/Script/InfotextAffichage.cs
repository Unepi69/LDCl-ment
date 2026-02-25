using UnityEngine;
using TMPro;

public class InfotextAffichage : MonoBehaviour
{
    private float timer;
    private bool timerSet = false;
    ParticleSystem  Poirticule;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Poirticule = GetComponentInChildren<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerSet)
        {
            timer = timer - 1 * Time.deltaTime;
        }

        if (timer < 0)
        {
            gameObject.SetActive(false);
        }
    }

    public void UpdateText(string text,Vector3 position)
    {
        this.GetComponent<TextMeshPro>().text = text;
        this.transform.position = position;
        timerSet = true;
        timer = 1;
        gameObject.SetActive(true);
    

    }
}
