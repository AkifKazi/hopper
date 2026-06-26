using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class SimpleParticleCircleTest : MonoBehaviour
{
    public Transform centerPoint;
    public float meshY = 1f;
    public float radius = 0.8f;
    public float angularSpeed = 2f;

    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    private void LateUpdate()
    {
        if (centerPoint == null)
            return;

        int count = ps.GetParticles(particles);
        Vector3 center = centerPoint.position;

        for (int i = 0; i < count; i++)
        {
            ParticleSystem.Particle p = particles[i];

            float age01 = 1f - (p.remainingLifetime / p.startLifetime);
            float angle = age01 * Mathf.PI * 2f * angularSpeed + i * 0.25f;

            Vector3 pos = center;
            pos.x += Mathf.Cos(angle) * radius;
            pos.z += Mathf.Sin(angle) * radius;
            pos.y = meshY;

            p.position = pos;
            p.velocity = Vector3.zero;

            particles[i] = p;
        }

        ps.SetParticles(particles, count);
    }
}