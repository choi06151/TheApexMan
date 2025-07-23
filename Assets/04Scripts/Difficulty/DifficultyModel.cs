using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameManager;

public class DifficultyModel : MonoBehaviour
{
    [SerializeField] private Enemy1Data[] _enemy1Datas;
    [SerializeField] private Enemy2Data[] _enemy2Datas;
    [SerializeField] private Enemy3Data[] _enemy3Datas;
    [SerializeField] private Enemy4Data[] _enemy4Datas;
    [SerializeField] private Enemy1Data[] _enemy5Datas;
    [SerializeField] private Enemy6Data[] _enemy6Datas;
    [SerializeField] private Boss1Data[] _boss1Datas;
    [SerializeField] private Boss2Data[] _boss2Datas;

    public Enemy1Data GetEnemy1DataByDifficulty(Difficulty diffculty)
    {
        return _enemy1Datas[(int)diffculty];
    }

    public Enemy2Data GetEnemy2DataByDifficulty(Difficulty diffculty)
    {
        return _enemy2Datas[(int)diffculty];
    }

    public Enemy3Data GetEnemy3DataByDifficulty(Difficulty diffculty)
    {
        return _enemy3Datas[(int)diffculty];
    }

    public Enemy4Data GetEnemy4DataByDifficulty(Difficulty diffculty)
    {
        return _enemy4Datas[(int)diffculty];
    }

    public Enemy1Data GetEnemy5DataByDifficulty(Difficulty diffculty)
    {
        return _enemy5Datas[(int)diffculty];
    }

    public Enemy6Data GetEnemy6DataByDifficulty(Difficulty diffculty)
    {
        return _enemy6Datas[(int)diffculty];
    }

    public Boss1Data GetBoss1DataByDifficulty(Difficulty diffculty)
    {
        return _boss1Datas[(int)diffculty];
    }

    public Boss2Data GetBoss2DataByDifficulty(Difficulty diffculty)
    {
        return _boss2Datas[(int)diffculty];
    }
}
