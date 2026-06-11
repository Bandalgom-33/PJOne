using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;

public class HealPackGenerator : MonoBehaviour
{
    [SerializeField] private HealPack healPackPrefab;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private Vector3 spawnPoint;

    private Transform _currentHealPack;
    private float _spawnTimer;
    private bool _isCoolDown;
    private Coroutine _healPackCoolDown;


    private void Start()
    {
        HealPack hpInstance = Instantiate(healPackPrefab, transform.position + spawnPoint, transform.rotation);
    
        _currentHealPack = hpInstance.transform;
        _currentHealPack.SetParent(transform);
        hpInstance.Init(this);
    
        _isCoolDown = false;
    }
    
    private void SetHealPack()
    {
        _currentHealPack.gameObject.SetActive(true);
    }

    public void UseHealPack()
    {
        _currentHealPack.gameObject.SetActive(false);
        _isCoolDown = true;
        _healPackCoolDown = StartCoroutine(HealPackCoolDown());
    }

    IEnumerator HealPackCoolDown()
    {
        while (_spawnTimer < spawnInterval)
        {
            _spawnTimer += Time.deltaTime;
            yield return null;
        }
        _isCoolDown = false;
        _healPackCoolDown = null;
        _spawnTimer = 0;
        SetHealPack();
        
    }
    

    
}
