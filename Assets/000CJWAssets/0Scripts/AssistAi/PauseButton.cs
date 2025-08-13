using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;
using UnityEngine.Rendering;

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButton : MonoBehaviour
{
    
    
    [Header("손가락 마디 목록")]
    public List<Transform> fingerJoints; // 손가락 10개 마디들

    [Header("감지 범위")]
    public float activationDistance = 0.1f;

    public bool isRestartButton;
 
    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.isPaused)
        {
            foreach (Transform joint in fingerJoints)
            {
                if (joint == null) continue; // 혹시 비어있는 마디가 있을 경우 방지

                float dist = Vector3.Distance(transform.position, joint.position);

                if (dist <= activationDistance)
                {
                    Debug.Log($"감지됨: {joint.name}, 거리: {dist}");


                    if (isRestartButton)
                    {
                        Scene currentScene = SceneManager.GetActiveScene();
                        SceneManager.LoadScene(currentScene.name);
                    }
                    else
                    {
                        GameManager.instance.SetPause(false);
                    }
                    
                    
                    break;
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, activationDistance);
    }
}



