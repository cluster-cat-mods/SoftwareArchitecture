using System;
using System.Collections;
using FSM.States;
using Unity.VisualScripting;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Statblock))]
    public class PlayerStatsController : MonoBehaviour
    {
        [SerializeField] private Statblock stats;
        private Color matCol;

        private void TakeDamage(int damage)
        {
            stats.health -= damage;
            StartCoroutine(DebugMaterialColor(Color.red));
            if (stats.health <= 0)
            {
                stats.health = 0;
                //die
            }
        }

        private void Heal(int  heal)
        {
            if (stats.health + heal <= stats.maxHealth)
            {
                stats.health = stats.maxHealth;
            }
            else
            {
                stats.health += heal;
            }
        }

        private void OnEnable()
        {
            EnemyAttackState.OnDamagePlayer += TakeDamage;
            matCol = GetComponentInChildren<Renderer>().material.color;
        }

        private void OnDisable()
        {
            EnemyAttackState.OnDamagePlayer -= TakeDamage;
        }

        private IEnumerator DebugMaterialColor(Color color)
        {
            Material mat = GetComponentInChildren<Renderer>().material;
            mat.color = color;
            yield return new WaitForSeconds(0.1f);
            mat.color = matCol;
        }
    }
    
    
}