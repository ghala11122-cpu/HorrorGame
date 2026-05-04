using UnityEngine;

public class KeypadOpenUI : MonoBehaviour

{

    public GameObject keypadUI;

    public Transform player;

    void Start()

    {

        keypadUI.SetActive(false);

    }

    void Update()

    {

        float distance = Vector3.Distance(player.position, transform.position);

        if (distance < 3f && Input.GetKeyDown(KeyCode.E))

        {

            keypadUI.SetActive(true);

            // Cursor.visible = true;

            // Cursor.lockState = CursorLockMode.None;

        }

    }

}