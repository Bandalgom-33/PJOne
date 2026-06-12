using System;

using UnityEngine;


public class HpBarBillBoard : MonoBehaviour

{

    private Transform _mainCamera;


    private void Awake()
    {
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main.transform;
        }
    }


    private void LateUpdate()
    {
        transform.rotation = _mainCamera.transform.rotation;
    }
}
