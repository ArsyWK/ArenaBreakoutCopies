using UnityEngine;
using UnityEditor;
public class Attachment : EditorWindow
{
    
    private GUIStyle gUIStyle;
    [MenuItem("Attachment Option",menuItem ="Window/Weapon/Attachments")]
  private static void getWindow()
  {
    GetWindow<Attachment>("Attachment Option");
  }
  private void OnGUI() {
    
  }
}
