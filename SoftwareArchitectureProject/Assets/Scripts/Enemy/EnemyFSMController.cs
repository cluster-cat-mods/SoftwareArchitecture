using System;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyFSMController : FSM.Controller
{
    private void Start()
    {
        fsm = new EnemyFSM();
    }
}
