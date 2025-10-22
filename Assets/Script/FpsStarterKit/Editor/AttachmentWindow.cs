using UnityEngine;
using UnityEditor;
using System;
public class AttachmentWindow : EditorWindow
{
    public Grip grip;
    public Sight sight;
    public Stock stock;
  private String saveFolder = "Asset/Attachment";
  public GameObject Weapon;
  [MenuItem("Tools/AttachmentEditor")]
  public static void ShowWindow()
  {
    GetWindow<AttachmentWindow>("AttachmentEditor");
  }
  private void OnGUI()
  {
    GUILayout.Label("AttachmentEditor", EditorStyles.boldLabel);
    saveFolder = EditorGUILayout.TextField("saveFolder", saveFolder);
    EditorGUILayout.Space(10);
    Weapon = (GameObject)EditorGUILayout.ObjectField("Weapon", Weapon, typeof(GameObject), false);
    if (Weapon == null)
    {
      EditorGUILayout.HelpBox("SelectAttachment", MessageType.Info);
      return;
    }
    
    EditorGUI.BeginChangeCheck();
    grip = (Grip)EditorGUILayout.ObjectField("Grip", grip, typeof(Grip), false);
    sight = (Sight)EditorGUILayout.ObjectField("Sight", sight, typeof(Sight), false);
    stock = (Stock)EditorGUILayout.ObjectField("Stock", stock, typeof(Stock), false);

    if (EditorGUI.EndChangeCheck()) EditorUtility.SetDirty(Weapon);
    EditorGUILayout.Space(10);
    if (GUILayout.Button("SaveChanges"))
    {
      AssetDatabase.SaveAssets();
      Debug.Log("AssetSaved");
    }

  }
}
