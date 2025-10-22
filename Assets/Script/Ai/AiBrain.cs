using UnityEngine;
using System.Threading;
using System;
using UnityEditor.Search;
using PimDeWitte.UnityMainThreadDispatcher;
using System.Collections;
[Serializable]
public class AiBrain : Blackboard
{
    private GameObject Entity;
    private Vector3 EntityPos;
    private Vector3 EntityForward;
    private Vector3 BotPos;
    private Vector3 BotForward;
    private bool InSight;
    float Magnitude;
    float Dp;
    public float Magnitude_threshold;


    private float Dot;
    
    Thread CalculateVar;
    AiState CurrentAiState = AiState.Ai_Walking | AiState.Ai_Sight_Active | AiState.Ai_Sight_Idle
    | AiState.Ai_Sight_Looking | AiState.Ai_Sight_Idle | AiState.Ai_Sight_Prioritize | AiState.Ai_Sight_GetLastKnownLoc | AiState.Ai_Weapon_Firing;
    private void Awake()
    {
        SystemOnline();
    }
    void Update()
    {
        InSight = Magnitude < Magnitude_threshold;
    }
    private void Start()
    {

    }
    private void CalculatingBlackboard()
    {

        EntityPos = Entity.transform.position;
        EntityForward = Entity.transform.forward;
        BotPos = transform.position;
        BotForward = transform.forward;

        Magnitude= Vector3.Distance(BotPos, EntityPos);
         Dp = Vector3.Dot(BotForward, EntityForward);
        UnityMainThreadDispatcher.Instance().Enqueue(() =>
        {

            MagnitudeBot_Player = Magnitude;
            Dot = Dp;
        });
    }
    private void SystemOnline()
    {
        disableState(AiState.Ai_Walking);
        disableState(AiState.Ai_Sight_Active);
        disableState(AiState.Ai_Sight_GetLastKnownLoc);
        disableState(AiState.Ai_Sight_Prioritize);
        disableState(AiState.Ai_Weapon_Firing);
    }

    IEnumerator WaitTime(float time)
    {
        yield return new WaitForSeconds(time);
    }
    IEnumerator StartBehaviour(float time)
    {
        if ((CurrentAiState & (AiState.Ai_Sight_Idle | AiState.Ai_Sight_Active)) != 0)
        {
            StartCoroutine(WaitTime(time));

        }
        yield return null;
    }
    IEnumerator Detection()
    {
        if (InSight)
        {
            
        }
        yield return MagnitudeBot_Player;
    }
}
