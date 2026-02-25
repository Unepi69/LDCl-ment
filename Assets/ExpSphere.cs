using UnityEngine;

public class ExpSphere : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int Expvalue = 100;
    int BaseXp = 50;
    Vector3 MiniSizeSphere;
    void Start()
    {
        MiniSizeSphere = transform.localScale;
        int rand = Random.Range(1, 6);
        Expvalue = BaseXp * rand;
        transform.localScale = MiniSizeSphere * rand;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetExpValue(int value)
    {
        Expvalue = value;
    }
    public int GetExpValue()
    {
        return Expvalue;
    }
    public int Pickup()
    {
        GetComponent<Collider>().enabled = false;
        this.transform.position = new Vector3(1000, 1000, 1000);
        return Expvalue;
    }


}
