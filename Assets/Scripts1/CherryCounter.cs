using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CherryCounter : MonoBehaviour
{
    Text CherryText;
    public static int CherryAmount;
    // Start is called before the first frame update
    void Start()
    {
        CherryText = GetComponent<Text>();
        
    }

    // Update is called once per frame
    void Update()
    {
        CherryText.text = CherryAmount.ToString();
    }
}
