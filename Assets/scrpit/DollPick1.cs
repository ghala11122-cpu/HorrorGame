using UnityEngine;

public class DollPick : MonoBehaviour

{

    public AudioSource childLaugh;

    public GameObject[] dollsToShow;

    public float distance = 3f;

    void Update()

    {

        if (Input.GetKeyDown(KeyCode.E))

        {

            Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, distance))

            {

               

                    if (childLaugh != null)

                        childLaugh.Stop();

                    for (int i = 0; i < dollsToShow.Length; i++)

                        dollsToShow[i].SetActive(true);

                    Destroy(gameObject);

                

            }

        }

    }

}