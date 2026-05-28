using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewHackingLevel", menuName = "Hacking System/Level Data")]
public class HackingLevelData : ScriptableObject
{
    public int gridWidth = 7;
    public int gridHeight = 7;

    [System.Serializable]
    public struct NodePair
    {
        public string pairName;
        public Sprite Icon;
        public Color pairColor; // Dùng để xác định loại linh kiện (Cyan, Orange...)\
        public Vector2Int startPos;
        public Vector2Int endPos;
    }

    public List<NodePair> nodePairs;
}