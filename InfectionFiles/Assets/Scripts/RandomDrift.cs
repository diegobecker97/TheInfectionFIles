using UnityEngine;

public class RandomDrift : MonoBehaviour
{
    public float radius;
    public float speed;
    public float changeInterval;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float timer;

    public Material GlowMaterial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        PickNewTarget();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * speed);
        
        timer += Time.deltaTime;
        if (timer >= changeInterval)
        {
            PickNewTarget();
            timer = 0f;
        }
    }

    void PickNewTarget()
    {
        Vector3 randomOffset = Random.insideUnitSphere * radius;
        targetPosition = startPosition + randomOffset;
    }

    public void Glow()
    {
        if (GlowMaterial)
        {
            foreach (Transform particle in transform)
            {
                Renderer renderer = particle.GetComponent<Renderer>();
                renderer.material = GlowMaterial;
            }
        }
    }
}
