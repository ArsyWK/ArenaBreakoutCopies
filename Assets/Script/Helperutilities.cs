using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public static class Helperutilities
{
    //check for missing weapon data or weapon at inventory at runtime
    public static void FolderToListGameobject(GameObject folder, List<GameObject> inventory)
    {
        try
        {
            folder.transform.Cast<Transform>()
            .Select(obj => obj != null ?
            obj.transform.GetChild(0).gameObject :
            throw new System.Exception("Error At" + MethodBase.GetCurrentMethod().Name))
            .ToList()
            .ForEach(T => inventory.Add(T));

        }
        catch (SystemException T)
        {
            Debug.Log(T.Message);
            foreach (Transform item in folder.transform)
            {
                inventory.Add(item.gameObject);
            }
        }
    }

    public static bool CheckAvailableElementList(List<GameObject> list)
    {
        return list.Any(item => item != null);
    }
    public static float DistanceBetween(GameObject A, GameObject B)
    {
        return Vector3.Distance(A.transform.position, B.transform.position);
    }
    public static Vector3 getDirectionAtoB(GameObject A, GameObject B, bool AtoB)
    {
        var Dir = Vector3.zero;
        if (AtoB) Dir = B.transform.position - A.transform.position;
        else Dir = A.transform.position - B.transform.position;
        return Dir;
    }

     public static float DotProduct(GameObject A,GameObject B)
    {
        return Vector3.Dot(A.transform.forward, B.transform.forward);
    }

    public static bool isInfront(GameObject A, GameObject B, float Threshold = 0.7f)
    {
        return Vector3.Dot(A.transform.forward.normalized, B.transform.forward.normalized) > Threshold;
    }
}
