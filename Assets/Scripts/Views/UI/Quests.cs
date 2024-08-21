using UnityEngine;

public class Quests : MonoBehaviour
{
    private const string _quests = "https://t.me/tonarchy_testbot";

    public void OpenQuests() => Application.OpenURL(_quests);
    
}
