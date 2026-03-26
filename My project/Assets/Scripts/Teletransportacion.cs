using UnityEngine;
public class Teletransportacion : MonoBehaviour
{
    public Transform Target;

    private float numEmpuje = 2;
    private void OnTriggerEnter(Collider other)
    {
        other.transform.position = new Vector3(Target.position.x + numEmpuje, Target.position.y, Target.position.z);
    }
}