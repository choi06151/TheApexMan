using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Difficulty
{
    Easy, Medium, Hard
}
public class DifficultyController : MonoBehaviour
{
    private DifficultyModel _model;
    private Difficulty _curDifficulty;

    private void Awake()
    {
        _model = GetComponent<DifficultyModel>();
        //SetDifficulty(Difficulty.Medium);
    }
    //private void Update()
    //{
    //    if(Input.GetKeyDown(KeyCode.L))
    //    {
    //        _curDifficulty++;
    //        _curDifficulty = (Difficulty)((int)_curDifficulty % 3);
    //    }    
    //}
    public void SetDifficulty(Difficulty difficulty)
    {
        _curDifficulty = difficulty;
    }

    public Enemy1Data GetEnemy1Data () => _model.GetEnemy1DataByDifficulty(_curDifficulty);
    public Enemy2Data GetEnemy2Data () => _model.GetEnemy2DataByDifficulty(_curDifficulty);
    public Enemy3Data GetEnemy3Data () => _model.GetEnemy3DataByDifficulty(_curDifficulty);
    public Enemy4Data GetEnemy4Data () => _model.GetEnemy4DataByDifficulty(_curDifficulty);
    public Enemy1Data GetEnemy5Data () => _model.GetEnemy5DataByDifficulty(_curDifficulty);
    public Enemy6Data GetEnemy6Data () => _model.GetEnemy6DataByDifficulty(_curDifficulty);
    public Boss1Data GetBoss1Data () => _model.GetBoss1DataByDifficulty(_curDifficulty);
    public Boss2Data GetBoss2Data () => _model.GetBoss2DataByDifficulty(_curDifficulty);
}
