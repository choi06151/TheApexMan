using UnityEngine;

public class SceneMeshCutterApplier : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SceneCube")) // 큐브에 "SceneCube" 태그 달아둘 것
        {
            Destroy(other.gameObject);
        }
    }
}