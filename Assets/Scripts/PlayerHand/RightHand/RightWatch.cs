using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RightWatch : MonoBehaviour
{
    public bool isCanOn;
    public GameObject targetObject; 
    private Transform playerCamera;
    public float dotThreshold = 0.9f; 
    public GameObject chipListPrefab;
    public GameObject chipListPanel;

    private bool prevState = false; // 이전 상태 저장

    void Start()
    {
        playerCamera = Camera.main.transform;
    }

    void Update()
    {
        bool currentState = IsObjectFacingCamera() && isCanOn&&IsHandNotFast();

        if (currentState != prevState)
        {
            if (currentState)
            {
                OnBecameTrue();
            }
            else
            {
                OnBecameFalse();
            }

            prevState = currentState; // 상태 갱신
        }
    }

    private bool IsObjectFacingCamera()
    {
        Vector3 toCamera = (playerCamera.position - targetObject.transform.position).normalized;
        Vector3 objectForward = targetObject.transform.forward;
        float dot = Vector3.Dot(-objectForward, toCamera);

        return dot > dotThreshold;
    }

    private bool IsHandNotFast()
    {
        return HandStatusDetectScript.instance.rightVelocity <0.2f;
    }
    private void OnBecameTrue()
    {
       
        targetObject.SetActive(true);
        PlayerStatus.instance.UpdateWeaponUI();
        WatchController.Instance.UpdateAllAttackUIStat();
        Debug.Log("RightWatch : True 상태가 되어 함수 호출됨!");
    }

    private void OnBecameFalse()
    {
        targetObject.SetActive(false);
        Debug.Log("RightWatch : False 상태가 되어 함수 호출됨!");
    }

    public void MakeChipList(ChipCreator.ChipType input)
    {
        GameObject newChip = Instantiate(chipListPrefab);
        newChip.transform.SetParent(chipListPanel.transform, false);
        newChip.GetComponent<EqipedChipsImage>().InitSet(input);
    }
}