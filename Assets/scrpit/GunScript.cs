using UnityEngine;

public class GunShoot : MonoBehaviour

{

    public Camera cam;

    public float range = 20f;

    void Update()

    {

        if (Input.GetMouseButtonDown(0))

        {

            Shoot();

        }

    }

    void Shoot()

    {

        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))

        {

            if (hit.transform.CompareTag("Enemy"))

            {

                Destroy(hit.transform.gameObject);

            }

        }

    }

}