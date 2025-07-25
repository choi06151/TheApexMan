using UnityEngine;

public class VREyeLevelSetting : MonoBehaviour
{
    public float targetEyeHeight = 1.6f;

    [SerializeField] private Transform rigRoot; // OVRPlayerController 또는 OVRCameraRig
    [SerializeField] private Transform vrCamera; // 일반적으로 CenterEyeAnchor

    private void Start()
    {
        if (rigRoot == null) rigRoot = Camera.main.transform.parent;
        if (vrCamera == null) vrCamera = Camera.main.transform;

        StartCoroutine(ApplyOffset());
    }

    System.Collections.IEnumerator ApplyOffset()
    {
        // HMD 초기화 기다림
        while (vrCamera.position.y < 0.01f)
            yield return null;

        float currentY = vrCamera.position.y;
        float offset = targetEyeHeight - currentY;

        // 🔥 핵심: rigRoot를 위로 이동시켜서 시점 자체를 보정
        rigRoot.position += new Vector3(0, offset, 0);

        Debug.Log($"[VREyeFixer] HMD.y = {currentY:F2} → rigRoot.y += {offset:F2}");
    }
}