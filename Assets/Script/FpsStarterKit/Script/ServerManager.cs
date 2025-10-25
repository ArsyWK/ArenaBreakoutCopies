using UnityEngine;
using UnityEngine.Networking;
using Unity.Netcode;
using System.Collections.Generic;
public class ServerManager : NetworkBehaviour
{
    public Dictionary<ulong, ulong> PlayerList = new(); //temp, supposed to be in server
    public static ServerManager instance;
    public ulong[] PID = { 1000UL, 900UL, 800UL,700UL,600UL,500UL,
    400UL,300UL,200UL,100UL };//Match Player ID
    private void Awake()
    {
        if (instance != null) instance = this; else Destroy(instance);
    }
    public override void OnNetworkSpawn()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnPlayerJoin;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnPlayerOut;
    }
    void OnPlayerOut(ulong id)
    {
        PlayerList.Remove(id);
    }
    void OnPlayerJoin(ulong id)
    {
        ControlPointNetwork.instance.AssignID(id);
    }
    
}
