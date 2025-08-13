using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    [Serializable]
    public class ClearedStageEntry
    {
        public GameManager.GameDifficulty difficulty;
        public int stage;
    }

    // ✅ Dictionary 대신 직렬화 가능한 List
    public List<ClearedStageEntry> clearedStages = new List<ClearedStageEntry>();

    public float allPlayTime;

    // WeaponData를 직접 저장하면 JSON 직렬화가 힘드니 이름(ID)만 저장
    public List<string> collectedWeapons = new List<string>();

    public int SeletedShortL;
    public int SeletedShortR;
    public int SeletedThrowL;
    public int SeletedThrowR;
    public int SeletedLong;

    // -----------------------------
    // 데이터 초기화
    public void DataInitialization()
    {
        clearedStages.Clear();
        allPlayTime = 0f;
        collectedWeapons.Clear();
        SeletedShortL = 0;
        SeletedShortR = 0;
        SeletedThrowL = 0;
        SeletedThrowR = 0;
        SeletedLong = 0;
        
    }

    
    // Stage 기록 업데이트
    public void UpdateClearedStage(GameManager.GameDifficulty difficulty, int stage)
    {
        // 이미 기록이 있는지 확인
        var entry = clearedStages.Find(e => e.difficulty == difficulty);
        if (entry != null)
        {
            if (stage > entry.stage)
                entry.stage = stage;
        }
        else
        {
            clearedStages.Add(new ClearedStageEntry { difficulty = difficulty, stage = stage });
        }
        
    }

    // 최대 스테이지 반환
    public int GetClearedStage(GameManager.GameDifficulty difficulty)
    {
        var entry = clearedStages.Find(e => e.difficulty == difficulty);
        return entry != null ? entry.stage : 0;
    }

    // 무기 관련
    public int GetCollectedWeaponAmount() => collectedWeapons.Count;

    public float GetAllPlayTime() => allPlayTime;
    public bool CheckIsCollected(string weaponID) => collectedWeapons.Contains(weaponID);

    public void GetNewWeapon(string weaponID)
    {
        if (!collectedWeapons.Contains(weaponID))
            collectedWeapons.Add(weaponID);
    }
}