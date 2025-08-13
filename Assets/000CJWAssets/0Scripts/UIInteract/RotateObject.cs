using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObject : MonoBehaviour
{
    // Start is called before the first frame update
    private Transform selfTransform;
    void Start()
    {
        selfTransform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        selfTransform.Rotate(0f, 0f, 3f); // 매 프레임 Z축으로 1도 회전
    }
}
