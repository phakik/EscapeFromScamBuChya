using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PipeLevelGenerator : MonoBehaviour
{
    public int width = 5;
    public int height = 5;
    public GameObject pipeStraight, pipeL;

    void Start()
    {
        SetupGrid();
        GenerateSolvableLevel();
    }

    void SetupGrid()
    {
        GridLayoutGroup layout = GetComponent<GridLayoutGroup>();
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = width;

        PipePuzzleManager.Instance.width = width;
        PipePuzzleManager.Instance.height = height;
        PipePuzzleManager.Instance.grid = new PipeTileUI[width, height];
        PipePuzzleManager.Instance.endPos = new Vector2Int(width - 1, height - 1);
    }

    void GenerateSolvableLevel()
    {
        // 1. Tạo một đường đi ngẫu nhiên từ (0,0) đến (W-1, H-1)
        List<Vector2Int> solutionPath = GeneratePath();

        // 2. Sinh Prefab dựa trên đường đi đã có
        for (int y = height - 1; y >= 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                GameObject prefab = GetPrefabForPos(pos, solutionPath);

                GameObject go = Instantiate(prefab, transform);
                PipeTileUI tile = go.GetComponent<PipeTileUI>();
                tile.gridPos = pos;
                PipePuzzleManager.Instance.grid[x, y] = tile;

                // 3. Thiết lập hướng đúng cho các ô thuộc Solution Path
                SetCorrectRotation(tile, pos, solutionPath);

                // 4. Xoay ngẫu nhiên (Trừ điểm đầu/cuối nếu bạn muốn giữ cố định)
                if (pos != PipePuzzleManager.Instance.startPos && pos != PipePuzzleManager.Instance.endPos)
                {
                    int randRots = Random.Range(0, 4);
                    for (int i = 0; i < randRots; i++) tile.RotateTile(false);
                }
            }
        }

        PipePuzzleManager.Instance.CheckWin();
    }

    List<Vector2Int> GeneratePath()
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = new Vector2Int(0, 0);
        path.Add(current);

        // Thuật toán đơn giản: Luôn tiến về phía End (phải hoặc lên) để không bị kẹt
        while (current != PipePuzzleManager.Instance.endPos)
        {
            if (current.x < width - 1 && (Random.value > 0.5f || current.y == height - 1))
                current.x++;
            else if (current.y < height - 1)
                current.y++;

            path.Add(current);
        }
        return path;
    }

    GameObject GetPrefabForPos(Vector2Int pos, List<Vector2Int> path)
    {
        int idx = path.IndexOf(pos);
        if (idx == -1) return (Random.value > 0.5f) ? pipeStraight : pipeL; // Ô rác

        // Nếu là ô trong đường đi, kiểm tra ô trước và ô sau để chọn loại ống
        if (idx == 0 || idx == path.Count - 1) return pipeStraight; // Đầu cuối tạm để thẳng

        Vector2Int prev = path[idx - 1];
        Vector2Int next = path[idx + 1];

        // Nếu 3 điểm thẳng hàng thì dùng ống thẳng, nếu quẹo thì dùng ống L
        if (prev.x == next.x || prev.y == next.y) return pipeStraight;
        return pipeL;
    }

    void SetCorrectRotation(PipeTileUI tile, Vector2Int pos, List<Vector2Int> path)
    {
        // Logic này để xoay ống về đúng hướng khớp với path trước khi bị trộn
        // (Bạn có thể bỏ qua nếu chấp nhận việc người chơi tự xoay mọi ô)
    }
}