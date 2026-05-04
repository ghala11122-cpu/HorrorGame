using UnityEngine;

using System.Collections;

public class DollPickup : MonoBehaviour

{

    public GameObject door;

    public GameObject monster;

    void Start()

    {

        monster.SetActive(false); // الوحش مخفي بالبداية

    }

    void Update()

    {

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5))

        {

            if (Input.GetMouseButtonDown(0))

            {

                if (hit.transform.CompareTag("doll"))

                {

                    Destroy(hit.transform.gameObject); // حذف الدمية

                    StartCoroutine(OpenDoorAfterTime());

                    StartCoroutine(ShowAndHideMonster());

                }

            }

        }

    }

    IEnumerator OpenDoorAfterTime()

    {

        yield return new WaitForSeconds(5f); // الباب يفتح بعد 5 ثواني

        door.SetActive(false);

    }

    IEnumerator ShowAndHideMonster()

    {

        yield return new WaitForSeconds(7f); // يظهر بعد 7 ثواني

        monster.SetActive(true);

        yield return new WaitForSeconds(7f); // يختفي بعد 7 ثواني من ظهوره

        monster.SetActive(false);

    }

}