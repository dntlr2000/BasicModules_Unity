using System;
using UnityEngine;

public class BasicPlayer : MonoBehaviour
{
    protected int playerId = 0;
    public State state;
    public PlayerMovement movement;
    

    protected virtual void Awake()
    {
        if (state == null)
        {
            state = GetComponent<State>();
        }
        if (movement == null)
        {
            movement = GetComponent<PlayerMovement>();
        }
    }

    protected virtual void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        //if (movement != null && state.CanAct)
        //{
            //movement.Move();
        //}
    }

    protected virtual void FixedUpdate()
    {
        //if (movement == null || !movement.isActiveAndEnabled) return;

        //movement.FixedMove();
    }

}

public class Player2D : BasicPlayer
{
    [SerializeField] protected Rigidbody2D rb;

    protected override void Awake()
    {
        base.Awake();

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
    }

    protected override void Start()
    {

    }

    protected override void Update()
    {

    }
}

public class Player3D : BasicPlayer
{
    [SerializeField] protected Rigidbody rb;

    protected override void Awake()
    {
        base.Awake();

        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
    }

    protected override void Start()
    {

    }

    protected override void Update()
    {

    }
}