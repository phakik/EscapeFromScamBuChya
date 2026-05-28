using UnityEngine;
using UnityEngine.UI;

public class PipeDebugger : MonoBehaviour
{
    private PipeTileUI tile;
    public Image[] debugIndicators; // Kéo 4 Image nhỏ (Trái, Trên, Phải, Dưới) vào đây

    void Start() => tile = GetComponent<PipeTileUI>();

    void Update()
    {
        if (tile == null || debugIndicators.Length < 4) return;

        for (int i = 0; i < 4; i++)
        {
            debugIndicators[i].color = tile.connectors[i] ? Color.green : Color.red;
        }
    }
}