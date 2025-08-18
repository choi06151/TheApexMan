using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [SerializeField] private GameSave _gameSave;
    [SerializeField] private string _savePath;


    private int _currentDataIdx;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _savePath = Path.Combine(Application.persistentDataPath, "save.json");
        LoadGame();
    }

    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            DeleteSaveFile();
        }
    }
    
    // 게임 저장 구조 로드
    public void LoadGame()
    {
        if (File.Exists(_savePath))
        {
            string json = File.ReadAllText(_savePath);
            _gameSave = JsonUtility.FromJson<GameSave>(json);
        }
        else
        {
            // 최초 실행 시 3개의 초기 데이터 생성
            _gameSave = new GameSave();
            for (int i = 0; i < 3; i++)
            {
                _gameSave.slots[i] = new PlayerData();
                _gameSave.slots[i].DataInitialization();
            }
            
            SaveGame();
        }
    }

    // 전체 저장
    public void SaveGame()
    {
        string json = JsonUtility.ToJson(_gameSave, true);
        File.WriteAllText(_savePath, json);
    }

    // 특정 슬롯의 데이터 반환
    public PlayerData GetPlayerData(int slotIndex) //데이터 가져오기 
    {
        if (slotIndex < 0 || slotIndex >= _gameSave.slots.Length)
            return null;
        
        _currentDataIdx = slotIndex;
        return _gameSave.slots[slotIndex];
    }

    // 특정 슬롯만 갱신 후 저장
    public void SavePlayerData(PlayerData data)
    {
        if (_currentDataIdx < 0 || _currentDataIdx >= _gameSave.slots.Length)
            return;

        
        _gameSave.slots[_currentDataIdx] = data;
        SaveGame();
    }

    // 특정 슬롯 초기화
    public void InitPlayerData(int slotIndex)
    {
        Debug.Log(slotIndex+"데이터초기화");
        if (slotIndex < 0 || slotIndex >= _gameSave.slots.Length)
            return;

        _gameSave.slots[slotIndex] = new PlayerData();
        _gameSave.slots[slotIndex].DataInitialization();
      
        SaveGame();
    }
    
    public void DeleteSaveFile()
    {
        if (File.Exists(_savePath))
        {
            File.Delete(_savePath);
            Debug.Log($"[SaveManager] 저장 파일 삭제 완료: {_savePath}");
        }
        else
        {
            Debug.Log("[SaveManager] 삭제할 세이브 파일이 없습니다.");
        }
    }
    
}




