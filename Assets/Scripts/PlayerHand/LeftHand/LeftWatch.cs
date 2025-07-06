using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftWatch : MonoBehaviour
{
    public bool isCanOn;
    public GameObject targetObject; 
    private Transform playerCamera;
    public float dotThreshold = 0.9f; // 0.7이면 약 45도
    public GameObject chipListPrefab;
    public GameObject chipListPanel;
    void Start()
    {
        playerCamera = Camera.main.transform;
    }

    void Update()
    {
        if (IsObjectFacingCamera()&&isCanOn)
        {
            targetObject.SetActive(true);
        }
        else
        {
            targetObject.SetActive(false);
        }
    }

    private bool IsObjectFacingCamera()
    {
        Vector3 toCamera = (playerCamera.position - targetObject.transform.position).normalized;
        Vector3 objectForward = targetObject.transform.forward; // 법선벡터로 forward 사용
        float dot = Vector3.Dot(-objectForward, toCamera);

        return dot > dotThreshold;
    }

    public void MakeChipList(ChipCreator.ChipType input) // 추후 내용을 삽입 해야함 
    {
        GameObject newChip = Instantiate(chipListPrefab);
        newChip.transform.SetParent(chipListPanel.transform, false);
        newChip.GetComponent<EqipedChipsImage>().InitSet(input);
    }
    
    
}