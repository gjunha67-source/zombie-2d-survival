using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    float speed = 7f;

    Vector3 _dir;
    void Start()
    {
        
    }

   
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        _dir = new Vector3(x, y, 0);

        transform.position += _dir * speed * Time.deltaTime;
    }
}
