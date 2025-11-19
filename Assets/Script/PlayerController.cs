using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction moveAction;
    public int maxHealth = 5;
    int currentHealth;

    Rigidbody2D rigidBody;
    private Vector2 move;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction.Enable();
        rigidBody = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;
        // currentHealth = 1;

        //test fps
        // QualitySettings.vSyncCount = 0;
        // Application.targetFrameRate = 10;
    }

    // Update is called once per frame
    void Update()
    {
        move = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        float moveUnit = 3f;
        Vector2 position = (Vector2)transform.position + move * (moveUnit * Time.deltaTime);
        rigidBody.MovePosition(position);
    }

    public bool changeHealth(int amount)
    {
        if (maxHealth <= currentHealth)
            return false;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        Debug.Log($"currentHealth = {currentHealth}");
        return true;
    }
}