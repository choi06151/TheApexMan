using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChipApply : MonoBehaviour
{
    public GameObject parentGameObject;
    public ChipAppeareance chipAppeareance;
    public ChipDisplay chipDisplay;
    private ChipCreator.ChipType _myChipType;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitSet(ChipCreator.ChipType input)
    {
        _myChipType = input;
        chipDisplay.InitSet(input);
    }

    public void WatchAbsorb(GameObject watch)
    {
       WatchIndicator watchIndicator = watch.GetComponent<WatchIndicator>();
       watchIndicator.MakeVFX();
       watchIndicator.GetChip(_myChipType); //시계에 새로운 타입 할당
        
       
        
        //Destroy(parentGameObject);
    }
}
