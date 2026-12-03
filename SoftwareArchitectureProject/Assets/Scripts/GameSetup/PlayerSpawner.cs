using System;
using DungeonGeneration;
using EventBus;
using UnityEngine;

namespace GameSetup
{
    public class PlayerSpawner : SetupManager
    {
        [SerializeField] private GameObject player;

        protected override void Setup(Dungeon dungeon)
        {
            if (player == null) throw new NullReferenceException("Player object is null");
            SpawnPlayer(dungeon.graph);
            EventBus<SpawnedPlayerEvent>.Publish(new SpawnedPlayerEvent(player));
        }

        private void SpawnPlayer(Graph<RectInt> graph) //O(1)
        {
            player.transform.position = new Vector3(graph.GetNodes()[1].center.x, transform.position.y + 1, graph.GetNodes()[1].center.y);
            player.gameObject.SetActive(true);
            Debug.Log("Spawned player");
        }
    }
}

