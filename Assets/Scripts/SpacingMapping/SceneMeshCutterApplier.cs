using UnityEngine;

public class SceneMeshCutterApplier : MonoBehaviour
{
    [Header("파괴 관련 설정")]
    public Material brokenMaterial;
    private Vector3 brokenScale = new Vector3(0.1f, 0.1f, 0.1f);
    public Mesh brokenMesh;  // ✅ 추가된 부서진 Mesh
    public float explosionForce = 150f;
    public float explosionRadius = 1.5f;
    public float upwardsModifier = 0.2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SceneCube"))
        {
            if (other.GetComponent<Rigidbody>() != null)
                return;

            GameObject cube = other.gameObject;

            // 1. 물리 속성 부여
            Rigidbody rb = cube.AddComponent<Rigidbody>();
            rb.mass = 0.5f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            // 2. 콜라이더를 일반 충돌로 설정
            Collider col = cube.GetComponent<Collider>();
            if (col != null)
                col.isTrigger = false;

            // 3. 머티리얼 교체
            if (brokenMaterial != null)
            {
                Renderer renderer = cube.GetComponent<Renderer>();
                if (renderer != null)
                    renderer.material = brokenMaterial;
            }

            // 4. 메쉬 교체
            // if (brokenMesh != null)
            // {
            //     MeshFilter filter = cube.GetComponent<MeshFilter>();
            //     if (filter != null)
            //         filter.mesh = brokenMesh;
            // }
            cube.transform.localScale = brokenScale;
            // 5. 물리 힘 가하기
            Vector3 explosionPos = cube.transform.position + Vector3.up * 0.1f;
            rb.AddExplosionForce(explosionForce, explosionPos, explosionRadius, upwardsModifier, ForceMode.Impulse);
            
            
            Destroy(cube,7.0f);
        }
    }
}