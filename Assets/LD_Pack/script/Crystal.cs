using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Crystal : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float SpeedRot = 360 / 10;
    Player Player;
    float PickupTime = 3;
    IEnumerator Cor;
    public int CrystalValue = 100;
    public float TimeProgress = 0;
    public AudioClip pickupSound;
    private AudioSource audioSource;

    void Start()
    {
    audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.RotateAround(this.transform.position, Vector3.up, SpeedRot * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Player p;
        if (other.TryGetComponent<Player>(out p))
        {
            Player = p;
            Cor = GettingPick(PickupTime);
            TimeProgress = PickupTime;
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
            }
        }
    }

    IEnumerator GettingPick(float time)
    {
        while (TimeProgress >= 0)
        {
            TimeProgress -= Time.deltaTime;
            Debug.Log("Progresse : " + TimeProgress);
            yield return null;
            if (TimeProgress <= 0)
            {
                audioSource.PlayOneShot(pickupSound);
                Player.TakeCrystal(CrystalValue);


                GetComponent<MeshRenderer>().enabled = false;
                GetComponent<Collider>().enabled = false;


                Destroy(gameObject, pickupSound.length);

            }
        }
    }
}
