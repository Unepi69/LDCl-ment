using UnityEngine;
using UnityEditor;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class UnlockableElement : MonoBehaviour
{
    public int KeyCode = 0;
    private int  LockNumber = 0;
    private int UnlockNumber = 0;
    [SerializeField]
    public List<Lever> Levers ;
    public AudioClip DoorSound;
    AudioSource audioSource;
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if(Levers.Count <=0)
        {
            Debug.LogWarning(this.name+" has no lever");
        }
    }
    public void AddLock(Lever Iojb)
    {

        if(Levers==null)
        {
            Levers = new List<Lever> ();
        }
        LockNumber++;
        Levers.Add(Iojb);
    }
    public List<Lever> ResetLevers()
    {
        List<Lever> tLevers = Levers;
        Levers = null;
        LockNumber = 0;
        return tLevers;
    }
    public virtual void OpenLock()
    {
        Debug.Log("La porte est ouverte");
        StartCoroutine(RotateDoorSmooth());
        PlayDoorSound();
    }
    public virtual void CloseLock(int id)
    {

    }
    public virtual void Unlock(int id,int keycode)
    {
        Debug.Log("Index : " + id);
        if(keycode == KeyCode)
        {
            UnlockNumber ++;
        }
        CheckOpening();
    }
    private void CheckOpening ()
    {
        Debug.Log("LeverCall");
        if(UnlockNumber >= LockNumber)
        {
            OpenLock();
        }
    }
   IEnumerator RotateDoorSmooth()
   {
    Quaternion startRot = transform.rotation;
    Quaternion endRot = Quaternion.Euler(0, transform.eulerAngles.y + 90f, 0);

    float duration = 1.2f;
    float t = 0;

    while (t < duration)
    {
        t += Time.deltaTime;
        float blend = t / duration;

        transform.rotation = Quaternion.Slerp(startRot, endRot, blend);

        yield return null;
    }

    transform.rotation = endRot;
   }

   void PlayDoorSound()
   {
    if(DoorSound !=null)
    audioSource.PlayOneShot(DoorSound);
   }
}
