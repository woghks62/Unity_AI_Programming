using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private MonserStats _stats;
    [SerializeField] private int _id;

    private void Start()
    {
        _id = _stats.Id;
        
        Debug.Log(_id);
    }


    /*
    [SerializeField] private EnemyTableParser _parser;
    [SerializeField] private int _id;
    [SerializeField] private EnemyData _data;

    private void Start()
    {
        _parser.TryGetEnemy(_id, out _data);
        gameObject.name = _data.Name;
    }*/
}
