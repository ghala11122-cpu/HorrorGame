using UnityEngine;

public class playercontrol : MonoBehaviour

{

    public float speed = 5f;

    public float mouseSpeed = 2f;

    public GameObject door;

    void Update()

    {


        float x = Input.GetAxis("Horizontal");

        float z = Input.GetAxis("Vertical");

        transform.Translate(new Vector3(x, 0, z) * speed * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * mouseSpeed;

        transform.Rotate(0, mouseX, 0);

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5))

        {

            if (Input.GetMouseButtonDown(0))

            {

                if (hit.transform.CompareTag("key"))

                {

                    Destroy(hit.transform.gameObject);

                    door.SetActive(false);

                }

            }

        }

    }

}