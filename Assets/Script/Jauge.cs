using UnityEngine;
using TMPro;

public class Jauge : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector2 BaseSizeBackground = Vector2.zero;
    Vector2 BasePosition = Vector2.zero;
    GameObject Background;
    GameObject Over;
    GameObject Text;

    float CurrentValue = 0f;
    float MaxValue = 1f;
    void Start()
    {
        Background = this.gameObject.transform.GetChild(0).gameObject;
        Over = this.gameObject.transform.GetChild(1).gameObject;
        Text = this.gameObject.transform.GetChild(2).gameObject;
        BaseSizeBackground = Background.GetComponent<RectTransform>().sizeDelta;
        BasePosition = Background.GetComponent<RectTransform>().position;

        Over.GetComponent<RectTransform>().sizeDelta = BaseSizeBackground;
        Over.GetComponent<RectTransform>().position = BasePosition;

        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public float ResizeOver(float PlayerCurrentXP ,float PlayerMaxXP){

        float pourcentJauge = PlayerCurrentXP / PlayerMaxXP;
        CurrentValue = pourcentJauge;

        float xsize = BaseSizeBackground.x * pourcentJauge;
        Vector2 finalsize = new Vector2(xsize, BaseSizeBackground.y);


        Over.GetComponent<RectTransform>().sizeDelta = finalsize;
        Over.GetComponent<RectTransform>();
        Text.GetComponent<TextMeshProUGUI>().text = "" + PlayerCurrentXP+ "/" + PlayerMaxXP;
        return CurrentValue;
    }
}
