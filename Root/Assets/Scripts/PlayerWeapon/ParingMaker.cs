using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParingMaker : MonoBehaviour
{
    public GameObject paringPrefab;  
    public float radius = 1f;  
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SpawnPlane();
        }
    }
    void SpawnPlane()
    {
        Transform eye = Camera.main.transform;

        float forwardDistance = 0.4f;

        // 🔹 yOffset을 -0.1 ~ 0.1 사이에서 랜덤하게
        float yOffset = Random.Range(-0.1f, 0.1f);

        Vector3 spawnPos = eye.position + eye.forward * forwardDistance + eye.up * yOffset;

        GameObject plane = Instantiate(paringPrefab);
        //plane.GetComponent<DissolveController>().OffEffect(5);
        plane.transform.position = spawnPos;

        // 🔹 X축 회전을 0~360 범위로 랜덤하게 지정
        float randomX = Random.Range(0f, 360f);
        Quaternion baseRotation = Quaternion.LookRotation(eye.forward);
        Quaternion tiltDown = Quaternion.Euler(randomX, -90f, 0f);

        plane.transform.rotation = baseRotation * tiltDown;

        plane.transform.SetParent(transform, worldPositionStays: true);
    }



    
}