using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class JumpscareTrigger : MonoBehaviour
{
    public Transform jumpscareCharacter; // Karakter yang akan jumpscare
    public Transform player; // Pemain utama (First Person)
    public Transform jumpscarePoint; // Titik tujuan sebelum jumpscare
    private NavMeshAgent agent;
    private bool hasTriggered = false;
    public Liat liat;

    private void Start()
    {
        agent = jumpscareCharacter.GetComponent<NavMeshAgent>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            StartCoroutine(JumpscareSequence());
        }
    }

    private IEnumerator JumpscareSequence()
{
    yield return new WaitForSeconds(0.1f); // Kasih delay kecil supaya agent aktif

    // Cek apakah agent ada dan sudah berada di NavMesh sebelum SetDestination()
    if (agent == null)
    {
        Debug.LogError("❌ NavMeshAgent tidak ditemukan di jumpscareCharacter!");
        yield break;
    }

    if (!agent.isOnNavMesh)
    {
        Debug.LogError("❌ jumpscareCharacter belum berada di NavMesh!");
        yield break;
    }

    // Set Destination ke jumpscarePoint
    agent.SetDestination(jumpscarePoint.position);
    Debug.Log("🚀 Karakter mulai bergerak ke jumpscare point!");

    // Tunggu sampai karakter sampai
    while (Vector3.Distance(jumpscareCharacter.position, jumpscarePoint.position) > 0.5f)
    {
        yield return null;
    }

    yield return new WaitForSeconds(1f);

    liat.liat1 = true;
}
}