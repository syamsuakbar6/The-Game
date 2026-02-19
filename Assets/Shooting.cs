using UnityEngine;

public class Shooting:MonoBehaviour
{
    public float damage = 25f;
    public float range = 100f;
    public Camera fpscam;


    public void Shoot()
    {   
        Debug.Log("SHOOTING");
        RaycastHit hit;

        if (Physics.Raycast(fpscam.transform.position, fpscam.transform.forward, out hit, range))
        {
            Debug.Log("KENAAAA: " + hit.transform.name);
            EnemyHealth enemy = hit.transform.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
        else
        {
            Debug.Log("TIDAK KENA APA APA");
        }
    }    
    
}
