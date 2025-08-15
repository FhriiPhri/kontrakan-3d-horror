using UnityEngine;

public class Liat : MonoBehaviour
{
    public float speed = 0.1f;
    Quaternion rotgoal;
    Vector3 dir;
    
    public bool liat1;
    public bool liat2;

    [Header("Liatin apa?")]
    [SerializeField] private Transform trget;
    [SerializeField] private Transform trget2;

    void Start()
    {
        
    }

    void Update()
    {
        if (liat1)
        {
            dir = (trget.position - transform.position).normalized;
            rotgoal = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotgoal, speed);
        }
        if (liat2)
        {
            dir = (trget2.position - transform.position).normalized;
            rotgoal = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotgoal, speed);
        }
    }
}