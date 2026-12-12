using System;
using UnityEngine;

public abstract class PlayerMovement : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 5f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public abstract void Move();

}
