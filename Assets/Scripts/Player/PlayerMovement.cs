using System;
using UnityEngine;

public abstract class PlayerMovement : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] protected Transform originTransform;
    //protected Vector3 moveDirection;

    [SerializeField] protected Vector3 minBounds, maxBounds;
    
    [SerializeField] protected Rigidbody rb;

    protected virtual void Awake()
    {

    }

    protected virtual void Start()
    {
        //if (originTransform == null) originTransform = GetComponent<Transform>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        
    }

    public abstract void Move();

    public virtual void FixedMove()
    {

    }

    public virtual void Jump() { }

    public virtual Vector3 restrictPosition(Vector3 newPosition)
    {
        if (minBounds == maxBounds) return newPosition;

        // x, y, z 축의 위치를 제한
        newPosition.x = Mathf.Clamp(newPosition.x, minBounds.x, maxBounds.x);
        newPosition.y = Mathf.Clamp(newPosition.y, minBounds.y, maxBounds.y);
        newPosition.z = Mathf.Clamp(newPosition.z, minBounds.z, maxBounds.z);

        return newPosition;
    }

    
}
