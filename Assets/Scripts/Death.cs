using UnityEngine;

public class Respawn : MonoBehaviour
{

    public Vector3 SpawnPoint;
    void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Enemy")
        {
            col.transform.position = SpawnPoint;
        }
    }


}
