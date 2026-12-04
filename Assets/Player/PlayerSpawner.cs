using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    //random value to spawn random position start game
    private Vector3 playerPos;

    protected void Start()
    {
        this.Spawn();
    }

    protected void Spawn()
    {
        playerPos.x = Random.Range(-5f, 5f);
        playerPos.y = Random.Range(-5f, 5f);
        Debug.Log($"Position player: {playerPos}");
        transform.parent.position = playerPos;
    }
}

