using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum BossPhases { Phase1, Phase2}

public class BossManager : MonoBehaviour
{
    public BoosHealth bossHealth;
    public WaypointFollower waypoint;
    public PlayerMovement pMove;
    private int _currentPhase;

    public List<Route> Routes;

    private float timer;
    private float phaseTime;

    private void Start()
    {
        GameObject.Find("Player").GetComponent<PlayerMovement>();
        StartPattern1();
        Debug.Log("BossManager: Started with Pattern 1");
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > phaseTime)
        {
            timer = 0;
            DeterminePhase();
        }
    }

    private void DeterminePhase()
    {
        if (bossHealth.currentHealth == 750)
        {
            StartPattern2();
            
        }
        else
        {
            StartPattern1();
        }

        if (bossHealth.currentHealth == 500)
        {
            StartPattern1();
        }
        else
        {
            StartPattern2();
        }

        if (bossHealth.currentHealth == 250)
        {
            StartPattern2();
        }
        else
        {
            StartPattern1();
        }

        if (bossHealth.currentHealth == 0)
        {
            bossHealth.Die();
        }
    }

    void StartPattern1()
    {
        waypoint.route = Routes[0];
        waypoint.speed = 10;
        _currentPhase = 1;
        //Debug.Log("BossManager: Started Pattern 1");
    }

    void StartPattern2()
    {
        waypoint.route = Routes[1];
        waypoint.speed = 10;
        _currentPhase = 2;
        //Debug.Log("BossManager: Started Pattern 2");
    }
}