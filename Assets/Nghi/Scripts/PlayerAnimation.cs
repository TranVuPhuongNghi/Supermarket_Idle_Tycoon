using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private readonly int moveSpeedHarsh = Animator.StringToHash("Speed");

    public void SetMoveSpeed(float speed)
    {
        animator.SetFloat(moveSpeedHarsh, speed);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
