using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class trap : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Player Player;
    IEnumerator Cor;
    int Damage = 50;
    float LaunchTime = 1;
    public AudioClip pickupSound;
    private AudioSource audioSource;

    public CameraShake CameraShake;
    private Slider healhBar;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        Player p;
        if (other.TryGetComponent<Player>(out p) )
        {
            Player = p;
            Cor = Launch(LaunchTime);
            StartCoroutine(Cor);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Player p;
        if (other.TryGetComponent<Player>(out p))
        {
            if (p == Player)
            {
                StopCoroutine(Cor);
                Player = null;
            }

        }
    }
    IEnumerator Launch(float time)
    {
   
        Debug.Log("Prepare to launch");
        yield return new WaitForSeconds(time);
        Player.TakeHit(Damage);
        Player.ApplyDamage(Damage);
        audioSource.PlayOneShot(pickupSound);
        if (CameraShake != null)
            CameraShake.Shake(0.15f, 0.1f);
        if (healhBar != null)
        {
            float newValue = Mathf.Clamp(healhBar.value - Damage, 0, healhBar.maxValue);
            healhBar.value = newValue;
        }
        if(Player != null)
        {
            Cor = Launch(LaunchTime);
            StartCoroutine(Cor);
        }
    }
}
