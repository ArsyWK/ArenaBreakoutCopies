using UnityEngine;
using Unity.Netcode;
using UnityEngine.Networking;
using System.Collections.Generic;
using System.Data.Common;
using System;
using System.Text.RegularExpressions;
using System.Linq;
public class ControlPointNetwork : NetworkBehaviour
{
    public static ControlPointNetwork instance;
    private ulong[] OnColliding;
    int PIDindex;



    ServerManager serverManager;
    [SerializeField] private float EnemyCaptureProgress;
    [SerializeField] private float FriendCaptureProgress;


    private void Awake()
    {
        if (instance != null) instance = this; else Destroy(instance);
        serverManager = ServerManager.instance;
    }

    public void AssignID(ulong id)
    {
        if (PIDindex < 0 || PIDindex > 9) return;
        ServerManager.instance.PlayerList[id] = ServerManager.instance.PID[PIDindex];
        PIDindex++;
    }
    public List<ulong> getNID_PID()
    {
        List<ulong> ulongs = new();
        foreach (var item in ServerManager.instance.PlayerList)
        {
            ulongs.Add(item.Value);
        }
        return ulongs;
    }

    void CapturePointINC(float CP)
    {
        if (CP == 100f) return;
        if (CP < 100f || CP > 0)
        {
            CP += 10 * Time.deltaTime;
        }
    }

    public void ShowPlayerList()
    {
        foreach (var key in ServerManager.instance.PlayerList)
        {
            Debug.Log("Key" + key.Key + "And" + "Value" + key.Value);
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void onPlayerinsideAreaServerRpc(ulong PNID)
    {

    }

    private void OnCollisionEnter(Collision other)
    {

        var player = other.gameObject.GetComponent<Player>();
        var netObj = other.gameObject.GetComponent<NetworkObject>();


        if (player == null || netObj == null) return;


        ulong netId = netObj.NetworkObjectId;


        if (ServerManager.instance.PlayerList.TryGetValue(netId, out ulong pid))
        {
            if (pid < 5)
            {
                CapturePointINC(EnemyCaptureProgress);
            }
            else if (pid >= 5 && pid < 10)
            {
                CapturePointINC(FriendCaptureProgress);
            }
        }
    }

  
//   foreach (var item in PlayerList)
//                 {
//                 if (Netcode == item.Key)
//                 {
//                     if (item.Value == PID[i])
//                     {
//                         if (i != 5)
//                         {
//                             CapturePointINC(EnemyCaptureProgress);
//                         }    
//                     }


//                 }
  
}