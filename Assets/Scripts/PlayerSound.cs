using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    private Player player;
    private float footstepTimer;
    private float footstepTimerMax = .1f;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        HandleFootSteps();
    }

    private void HandleFootSteps()
    {
        footstepTimer -= Time.deltaTime;
        if(footstepTimer <= 0f)
        {
            footstepTimer = footstepTimerMax;
            // Play footstep sound
            if(!player.IsWalking())
            {
                return;
            }
            float volume = 1f;
            SoundManager.Instance.PlayFootstepSound(player.transform.position, volume);
        }
    }

}
