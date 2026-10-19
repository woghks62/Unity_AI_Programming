using System;
using Unity.VisualScripting;
using UnityEngine;
using Unity.Behavior;
using UnityEngine.InputSystem;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private InputActionReference _damageInput;
    [SerializeField] private int _health;
    private BehaviorGraphAgent _behaviorGraph;
    
    void Awake()
    {
        _behaviorGraph = GetComponent<BehaviorGraphAgent>();
    }

    private void Start()
    {
        _behaviorGraph.SetVariableValue("Health", _health);
    }

    private void OnEnable()
    {
        _damageInput.action.Enable();
        _damageInput.action.performed += OnDamage;
    }
    
    private void OnDamage(InputAction.CallbackContext context)
    {
        _health -= 1;
        _behaviorGraph.SetVariableValue("Health", _health);
    }
    
    // void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Space))
    //     {
    //         TakeDamage();
    //     }
    // }

    // private void TakeDamage()
    // {
    //     Debug.Log(0);
    //     _behaviorGraph.SetVariableValue("HP", 0);
    // }

   
}
