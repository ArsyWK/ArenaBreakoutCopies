using UnityEngine;
using System.Collections.Generic;
using Unity.Networking;
using Unity.Netcode;
public class ControlPointManager : MonoBehaviour {
    public static ControlPointManager instance;
//     private void Awake() {
//         if (instance != null) instance = this; else Destroy(instance);
//     }
//     public bool Entered;
//     void OnCollisionEnter(Collision other)
//     {
//         var player = other.gameObject.GetComponent<Player>();
//         var NID = other.gameObject.GetComponent<NetworkObject>();
//         Entered = player & NID;
//     }
}