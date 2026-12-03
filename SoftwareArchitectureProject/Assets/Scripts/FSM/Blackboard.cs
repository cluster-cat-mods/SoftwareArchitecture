using System;
using System.Collections.Generic;
using Player;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

namespace FSM
{
    /// <summary>
    /// Shared data container (Blackboard) used by FSM states to access and store relevant information.
    /// </summary>
    [Serializable, RequireComponent(typeof(Statblock))]
    public class Blackboard : MonoBehaviour
    {
        public Statblock statblock;
        public List<Transform>  wayPoints;
        public int currentWayPoint = 0;
        private bool _setTarget = false;
        public bool setTarget
        {
            get
            {
                bool currentValue = this._setTarget;
                this._setTarget = false;
                return currentValue;
            }
            set => _setTarget = value;
        }

        public Transform target;
        public Vector3 targetPosition;           // Target position for alignment or movement
        public float rotateSpeed = 180f;         // Rotation speed in degrees per second
        public Transform stateOwnerTransform;    // The transform of the FSM owner
        public float attackInterval = 0.5f;      // Time between attacks
        public float distanceThreshold = 0.3f;   // Distance tolerance for reaching a destination
        public float waitingTime = 3f;
        public float followRange = 10f;
    }
    
    
}