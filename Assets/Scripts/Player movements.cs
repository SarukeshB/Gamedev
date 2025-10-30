using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 6;
    public float horizontalSpeed = 3;
    public float rightLimit = 5.5f;
    public float leftLimit = -5.5f;

    void Update()
    {
        // Constant forward movement (frame-rate independent)
        transform.Translate(Vector3.forward * Time.deltaTime * playerSpeed, Space.World);

        // Movement when 'A' OR 'Left Arrow' key is pressed
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            // Boundary Check: ONLY move left if the current X position is greater than the left limit
            if (this.gameObject.transform.position.x > leftLimit)
            {
                transform.Translate(Vector3.left * Time.deltaTime * horizontalSpeed);
            }
        }

        // Movement when 'D' OR 'Right Arrow' key is pressed
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            // Boundary Check: ONLY move right if the current X position is less than the right limit
            if (this.gameObject.transform.position.x < rightLimit)
            {
                // Vector3.left * -1 moves the player to the right
                transform.Translate(Vector3.left * Time.deltaTime * horizontalSpeed * -1);
            }
        }
    }
}