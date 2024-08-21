using UnityEngine;

public class Quests : MonoBehaviour
{
    private const string _quests = "https://t.me/TonarchyBot";

    public void OpenQuests() => Application.OpenURL(_quests);
    
}
