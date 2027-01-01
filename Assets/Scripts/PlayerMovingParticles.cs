using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerMovingParticles : MonoBehaviour
{
    [SerializeField] private Transform particleVisual;

    private Player player;
    private ParticleSystem particles;
    private bool emitting;

    private void Awake()
    {
        player = GetComponent<Player>();
        particles = particleVisual.GetComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void LateUpdate()
    {
        bool shouldEmit = player.IsWalking();
        if (shouldEmit == emitting) return;

        emitting = shouldEmit;
        if (emitting)
        {
            particles.Play(true);
        }
        else
        {
            particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
