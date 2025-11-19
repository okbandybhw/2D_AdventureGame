using System;
using UnityEngine;

public class CollectibleHealth : MonoBehaviour
{
    [SerializeField] private int changeHealthVal;

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();
        if (!controller)
            return;
        if (controller.changeHealth(changeHealthVal))
            Destroy(gameObject);
    }
}