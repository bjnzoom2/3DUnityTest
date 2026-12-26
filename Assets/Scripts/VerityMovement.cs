using UnityEngine;

public class VerityMovement : MonoBehaviour
{
    [SerializeField] private GameObject player;
    private Rigidbody rigidbody;

    private Vector3 direction = new();
    private float distance = 0.0f;
    private float minDistance = 4.0f;

    private float torqueScale = 10.0f;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Vector3 unfilteredDir = player.transform.position - transform.position;
        direction = new Vector3(unfilteredDir.x, 0.0f, unfilteredDir.z).normalized;
        distance = Vector2.Distance(new(player.transform.position.x, player.transform.position.z), new(transform.position.x, transform.position.z));
    }

    private void FixedUpdate()
    {
        if (distance > minDistance)
        {
            rigidbody.AddTorque(Vector3.Cross(Vector3.up, direction) * torqueScale, ForceMode.Acceleration);
        }
    }
}
