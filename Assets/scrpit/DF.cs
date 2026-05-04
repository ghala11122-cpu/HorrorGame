using UnityEngine;

public class DF : MonoBehaviour

{

    public Transform p;

    public float s = 2f;

    void Update()

    {

        if (p == null) return;

        transform.LookAt(p);

        transform.position = Vector3.MoveTowards(

            transform.position,

            p.position,

            s * Time.deltaTime

        );

    }

}