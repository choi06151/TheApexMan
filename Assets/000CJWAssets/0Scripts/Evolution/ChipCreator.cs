using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChipCreator : MonoBehaviour
{
    public GameObject ChipPrefab;

    public enum ChipType
    {
        LongSwordEnhancer,
        ShortSwordEnhancer,
        ParingFailAttackFeedBack,
        ParingFailDefenseFeedBack,
        MakeBonusThrow,
        AddShortDamage,
        AddLongDamage,
        AddThrowDamage,
        ApplyAbsorbFuntion,
        AddMaxHp,
    }

    // 중복 허용되는 타입
    private HashSet<ChipType> duplicateAllowedTypes = new HashSet<ChipType>
    {
        ChipType.AddShortDamage,
        ChipType.AddLongDamage,
        ChipType.AddThrowDamage
    };

    // 현재 뽑기 대상 풀
    private List<ChipType> availableChipTypes = new List<ChipType>();

    private List<GameObject> _spawnedChips = new List<GameObject>();
    void Start()
    {
        // 처음에는 모든 타입이 뽑기 가능
        foreach (ChipType type in System.Enum.GetValues(typeof(ChipType)))
        {
            availableChipTypes.Add(type);
        }
    }

    


    public void Create3PiecesChip()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("Main Camera not found.");
            return;
        }

        Vector3 camForward = cam.transform.forward.normalized;
        Vector3 camRight = cam.transform.right.normalized;
        Vector3 camPosition = cam.transform.position + camForward * 0.5f; // 카메라 앞 2m 지점

        float sideOffset = 0.25f; // 왼쪽, 오른쪽으로 약간 벌려서 배치

        // 정면
        Vector3 frontPos = camPosition;

        // 왼쪽
        Vector3 leftPos = camPosition - camRight * sideOffset;

        // 오른쪽
        Vector3 rightPos = camPosition + camRight * sideOffset;

        // Instantiate
        CreateChipAtPosition(frontPos, cam.transform.rotation);
        CreateChipAtPosition(leftPos, cam.transform.rotation);
        CreateChipAtPosition(rightPos, cam.transform.rotation);
    }

    private void CreateChipAtPosition(Vector3 position, Quaternion rotation)
    {
        ChipType selectedType = GetRandomChipType();

        GameObject chip = Instantiate(ChipPrefab, position, rotation);
        chip.GetComponent<CheckHandToChip>().chipApply.InitSet(selectedType);
        _spawnedChips.Add(chip);
    }

    public void RemoveSpawnedChips()
    {
        foreach (var chip in _spawnedChips)
        {
            if (chip != null)
            {
                Destroy(chip);
            }
        }

        if (GameManager.instance.CurrentState != GameManager.GameState.WeaponSelect)
        {
            GameManager.instance.OnTraitsSelected();
        }
       
    }
    private ChipType GetRandomChipType()
    {
        if (availableChipTypes.Count == 0)
        {
            Debug.LogWarning("ChipType pool is empty! Only duplicates can be generated.");
            // fallback : 중복 허용 타입 중 하나만 생성
            ChipType[] dupArray = new ChipType[duplicateAllowedTypes.Count];
            duplicateAllowedTypes.CopyTo(dupArray);
            return dupArray[Random.Range(0, dupArray.Length)];
        }

        int idx = Random.Range(0, availableChipTypes.Count);
        ChipType selected = availableChipTypes[idx];

        // 만약 중복 불가 타입이라면 pool 에서 제거
        if (!duplicateAllowedTypes.Contains(selected))
        {
            availableChipTypes.RemoveAt(idx);
        }

        return selected;
    }
}