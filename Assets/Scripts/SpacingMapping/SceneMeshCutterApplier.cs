using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SceneMeshCutterApplier : MonoBehaviour
{
    [Header("파괴 관련 설정")]
    public Material barrierMaterial;
    public Material brokenMaterial;
    private Vector3 brokenScale = new Vector3(0.1f, 0.1f, 0.1f);
    public Mesh brokenMesh;  // ✅ 추가된 부서진 Mesh
    public float explosionForce = 150f;
    public float explosionRadius = 1.5f;
    public float upwardsModifier = 0.2f;

    public AudioClip brokenSfx;
    
    public class SceneCubeReplica
    {
        public GameObject replicaObject;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
    }

    public List<SceneCubeReplica> replicaCubes = new List<SceneCubeReplica>();
    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("SceneCube"))
    {
        if (other.GetComponent<Rigidbody>() != null)
            return;

        GameObject cube = other.gameObject;
        Destroy(cube.GetComponent<NavMeshObstacle>());
        // ✅ 복제 생성
        GameObject replica = GameObject.CreatePrimitive(PrimitiveType.Cube);
        replica.transform.position = cube.transform.position;
        replica.transform.rotation = cube.transform.rotation;
        replica.transform.localScale = cube.transform.localScale; // 콜라이더 약간 더 큼

        // 메쉬 필터 복사 (선택 사항)
        MeshFilter origMesh = cube.GetComponent<MeshFilter>();
        MeshFilter copyMesh = replica.GetComponent<MeshFilter>();
        if (origMesh != null && copyMesh != null)
        {
            copyMesh.mesh = origMesh.mesh;
        }

        // ✅ 메터리얼 비활성화 (투명)
        Renderer rend = replica.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material = barrierMaterial;
            rend.enabled = false; // 완전히 안 보이게
        }

        // ✅ Collider만 유지, 충돌용
        Collider col = replica.GetComponent<Collider>();
        if (col != null)
        {
            Destroy(col);
        }

        // ✅ Rigidbody 없이 고정 상태 유지

        // ✅ 리스트에 저장
        SceneCubeReplica info = new SceneCubeReplica
        {
            replicaObject = replica,
            position = replica.transform.position,
            rotation = replica.transform.rotation,
            scale = replica.transform.localScale
        };

        replicaCubes.Add(info);

        // 👇 원본 큐브 파괴 처리 -------------------------

        // 1. Rigidbody
        Rigidbody rb = cube.AddComponent<Rigidbody>();
        rb.mass = 0.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // 2. Collider
        Collider origCol = cube.GetComponent<Collider>();
        if (origCol != null)
            origCol.isTrigger = false;

        // 3. 머티리얼
        if (brokenMaterial != null)
        {
            Renderer renderer = cube.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material = brokenMaterial;
        }

        // 4. 크기 및 메쉬 변경 (선택)
        cube.transform.localScale = brokenScale;

        SoundManager.Instance.PlaySound(brokenSfx,0.1f); //벽 폭발 소리
        // 5. 폭발력
        Vector3 explosionPos = cube.transform.position + Vector3.up * 0.1f;
        rb.AddExplosionForce(explosionForce, explosionPos, explosionRadius, upwardsModifier, ForceMode.Impulse);

        GameManager.instance.AddNewDestroyedCube(replicaCubes);
        Destroy(cube, 2f);
    }
}

}