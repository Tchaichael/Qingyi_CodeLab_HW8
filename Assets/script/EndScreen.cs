using UnityEngine;

public class EndScreen : MonoBehaviour
{
    private void OnGUI()
    {
        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontSize = Mathf.Clamp(Screen.height / 12, 24, 64);
        title.fontStyle = FontStyle.Bold;
        title.normal.textColor = Color.white;

        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "You made it!", title);
    }
}
