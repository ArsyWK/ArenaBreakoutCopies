using UnityEngine;
using Unity.Netcode;
using UnityEngine.Networking;
using System.Collections.Generic;
using System.Data.Common;
using System;
using System.Text.RegularExpressions;
public class ControlPointNetwork : NetworkBehaviour
{

    Dictionary<ulong, ulong> PlayerList = new();
    public static ControlPointNetwork instance;

    private void Awake()
    {
        if (instance != null) instance = this; else Destroy(instance);
    }
    int PIDindex;
    List<ulong> PlayerID = new() { 1000UL, 900UL, 800UL,700UL,600UL,500UL,
    400UL,300UL,200UL,100UL };
    [SerializeField] private float CaptureProgress;
    public override void OnNetworkSpawn()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnPlayerJoin;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnPlayerOut;
    }

    public List<ulong> getNID_PID()
    {
        List<ulong> ulongs = new();
        foreach (var item in PlayerList)
        {
            ulongs.Add(item.Value);
        }
        return ulongs;
    }
    void OnPlayerOut(ulong id)
    {
        PlayerList.Remove(id);
    }
    void OnPlayerJoin(ulong id)
    {
        if (PIDindex > 9 || PIDindex < 0) return;
        PlayerList[id] = PlayerID[PIDindex];
        PIDindex++;
    }

    public void ShowPlayerList()
    {
        foreach (var key in PlayerList)
        {
            Debug.Log("Key" + key.Key + "And" + "Value" + key.Value);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        var player = other.gameObject.GetComponent<Player>();
        var NID = other.gameObject.GetComponent<NetworkObject>();
        if (!player && !NID) return;
        var Netcode = NID.NetworkObjectId;
        foreach (var item in PlayerList)
        {
            if (Netcode == item.Key)
            {
                if (CaptureProgress == 100f) return;
                if (CaptureProgress < 100f || CaptureProgress > 0)
                {
                    CaptureProgress += 10*Time.deltaTime;
                }
            }
        }
    }
  
}