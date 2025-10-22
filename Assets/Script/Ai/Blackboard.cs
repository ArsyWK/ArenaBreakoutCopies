using UnityEngine;
using System;


public class Blackboard : MonoBehaviour
{
    protected float MagnitudeBot_Player;
    private GameObject Entity;
    protected float DotProduct;
    protected enum AiState
    {
        Ai_Walking = 1 << 6,
        Ai_Sight_Active = 1 << 7,
        Ai_Sight_Idle = 1 << 8,
        Ai_Sight_Looking = 1 << 9,
        Ai_Sight_Prioritize = 1 << 10,
        Ai_Sight_GetLastKnownLoc = 1 << 11,
        Ai_Weapon_Firing = 1 << 12

    }

    AiState CurrentAiState;
    
     protected void disableState(AiState flag)
    {
        CurrentAiState &= ~flag;
    }
    protected void enableState(AiState flag)
    {
        CurrentAiState |= flag;
    }
    protected bool returnState(AiState flag)
    {
        return (CurrentAiState & flag) != 0;
    }

    }

