using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    
    
    private Dictionary<GameManager.GameDifficulty, int> clearedStages 
        = new Dictionary<GameManager.GameDifficulty, int>();

    private float _allPlayTime;
    private float _currentPlayTime; //지금까지 총 플레이시간 
    private bool _isPlaying;
    private List<WeaponData> _colleteData=new List<WeaponData>(); // 지금까지 총 모은 무기 
    void Start()
    {
        if(_isPlaying)
            _currentPlayTime += Time.deltaTime;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void UpdateClearedStage(GameManager.GameDifficulty difficulty, int stage) // 지금까지의 스테이지 기록 
    {
        if (clearedStages.ContainsKey(difficulty))
        {
            // 더 높은 스테이지만 갱신
            if (stage > clearedStages[difficulty])
            {
                clearedStages[difficulty] = stage;
            }
        }
        else
        {
            // 혹시 없으면 새로 추가
            clearedStages[difficulty] = stage;
        }
    }
    
    public int GetClearedStage(GameManager.GameDifficulty difficulty) //현재 난이도의 최대 클리어 스테이지반환 
    {
        if (clearedStages.ContainsKey(difficulty))
        {
            return clearedStages[difficulty];
        }
        else
        {
            return 0;
        }
    }

    public int GetCollectdWeaponAmount()
    {
        return _colleteData.Count;
    }


    public bool CheckIsCollected(WeaponData weapon)
    {
        return _colleteData.Contains(weapon);
    }

    public void GetNewWeapon(WeaponData weapon)
    {
        _colleteData.Add(weapon);
    }

    public float GetCurrentPlayTime()
    {
        return _currentPlayTime;
    }
}
