using UnityEngine;

using TMPro;

public class HeadPick : MonoBehaviour

{

    public TextMeshProUGUI winText;

    public int count = 0;

    public int required = 2;

    void Start()

    {

        winText.gameObject.SetActive(false);

    }

    void OnMouseDown()

    {

        Destroy(gameObject);

        count++;

        if (count >= required)

        {

            winText.text = "You are safe";

            winText.gameObject.SetActive(true);

        }

    }

}