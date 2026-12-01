using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    //random value to spawn random position start game
    private float randomPos = 0;
    private Vector3 playerPos;

    protected void Awake()
    {
        this.RandomSpawn();
    }

    protected void RandomSpawn()
    {
        randomPos = Random.Range(0f, 10f);
    }

    protected void Start()
    {
        this.Spawn();
    }

    protected void Spawn()
    { 
        playerPos.x = randomPos;
        playerPos.y = randomPos;
        Debug.Log($"Position player: {playerPos}");
        transform.position = playerPos;
    }
}
