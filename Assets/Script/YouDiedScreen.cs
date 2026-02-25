using UnityEngine;

public class YouDiedScreen : MonoBehaviour
{
    public GameObject youDiedScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ShowScreen()
    {
        youDiedScreen.SetActive(true);
        
        Time.timeScale = 0f;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
