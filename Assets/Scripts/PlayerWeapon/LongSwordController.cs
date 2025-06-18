using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LongSwordController : MonoBehaviour
{
    private Transform _leftHand;
    private Transform _rightHand;

    private Transform _mainHand;
    private Transform _subHand;
    private bool _isActive;

    private Vector3 _direction;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_isActive)
        {
            transform.position = _mainHand.position;
            _direction = (_subHand.position - _mainHand.position).normalized;
            transform.rotation = Quaternion.LookRotation(_direction);
        }
    }


    public void Activate(bool isLeftHand)
    {
        _leftHand=WeaponControl.instance.leftHand.transform;
        _rightHand=WeaponControl.instance.rightHand.transform;
        
        if (isLeftHand)
        {
            _mainHand=_leftHand;
            _subHand=_rightHand;
        }
        else
        {
            _mainHand=_rightHand;
            _subHand=_leftHand;
        }
        
        _isActive = true;

    }
}
