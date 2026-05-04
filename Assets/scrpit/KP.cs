using UnityEngine;

using TMPro;

using UnityEngine.SceneManagement; // مهم جدًا

public class KP : MonoBehaviour

{

    private TextMeshProUGUI textUI;

    public float distance = 5f;

    void Start()

    {

        textUI = FindObjectOfType<TextMeshProUGUI>();

    }

    void Update()

    {

        if (Input.GetKeyDown(KeyCode.E))

        {

            Ray ray = Camera.main.ScreenPointToRay(

                new Vector3(Screen.width / 2, Screen.height / 2)

            );

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, distance))

            {

                if (hit.collider.CompareTag("Key"))

                {

                    textUI.text = "You are safe";

                    Destroy(hit.collider.gameObject);

                    SceneManager.LoadScene("safe"); // 👈 هنا النقل

                }

            }

        }

    }

}