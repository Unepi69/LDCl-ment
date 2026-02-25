using UnityEngine;

public class gold : MonoBehaviour
{
    public AudioClip pickupSound;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int goldvalue = 100;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }
    public void SetGoldValue(int value)
    {
        goldvalue = value;
    }
    public int GetGoldValue()
    {
        return goldvalue;
    }
    public int Pickup()
    {
        audioSource.PlayOneShot(pickupSound);
        GetComponent<Collider>().enabled = false;
        this.transform.position = new Vector3(1000, 1000, 1000);
        return goldvalue;
    }
}
