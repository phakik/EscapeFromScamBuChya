using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;

public class HackingPuzzleManager : MonoBehaviour
{
    public HackingLevelData currentLevel;
    public GameObject cellPrefab;
    public HackingTerminalInteractable terminal;

    private HackingCell[,] allCells;
    private List<List<Vector2Int>> paths; // Lưu trữ danh sách các đường nối
    private int activePairIndex = -1; // Cặp nào đang được nối

    void Start()
    {
        InitializeGrid();
    }

    void InitializeGrid()
    {
        allCells = new HackingCell[currentLevel.gridWidth, currentLevel.gridHeight];
        paths = new List<List<Vector2Int>>();

        for (int i = 0; i < currentLevel.nodePairs.Count; i++) paths.Add(new List<Vector2Int>());

        // Tạo lưới UI
        for (int y = currentLevel.gridHeight - 1; y >= 0; y--)
        {
            for (int x = 0; x < currentLevel.gridWidth; x++)
            {
                GameObject obj = Instantiate(cellPrefab, transform);
                HackingCell cell = obj.GetComponent<HackingCell>();
                Vector2Int pos = new Vector2Int(x, y);
                cell.Init(pos, this);
                allCells[x, y] = cell;

                // Tô màu các node nguồn/đích ban đầu
                int pairIdx = GetNodePairIndex(pos);
                if (pairIdx != -1)
                {
                    // Lấy màu và icon từ Level Data truyền vào
                    cell.SetCell(currentLevel.nodePairs[pairIdx].pairColor, currentLevel.nodePairs[pairIdx].Icon);
                    cell.SetScale();
                }
                else
                {
                    // Ô trống thì cho màu xám tối và không có hình
                    cell.SetCell(new Color(0.134f, 0.203f, 0.135f, 1f), null);
                }
            }
        }
    }

    int GetNodePairIndex(Vector2Int pos)
    {
        for (int i = 0; i < currentLevel.nodePairs.Count; i++)
        {
            if (currentLevel.nodePairs[i].startPos == pos || currentLevel.nodePairs[i].endPos == pos)
                return i;
        }
        return -1;
    }

    // --- Xử lý kéo thả nối dây ---

    // Cập nhật OnCellDown để khi vừa nhấn chuột vào nốt, nó sáng lên ngay lập tức
    public void OnCellDown(HackingCell cell)
    {
        int pairIdx = GetNodePairIndex(cell.coords);
        if (pairIdx != -1)
        {
            activePairIndex = pairIdx;
            ClearPath(pairIdx); // Reset sạch sẽ nốt và đường cũ

            AddToPath(pairIdx, cell.coords);

            // UX Bonus: Khi vừa nhấn chuột xuống nốt đầu tiên, cho nó sáng lên luôn
            // để người chơi biết là họ đang bắt đầu kéo từ nốt này.
            cell.SetGlow(currentLevel.nodePairs[pairIdx].pairColor);
        }
    }

    public void OnCellEnter(HackingCell cell)
    {
        if (activePairIndex == -1) return;

        // Không cho đè lên đường dây khác
        if (IsCellOccupied(cell.coords, activePairIndex)) return;

        // Chỉ cho nối với ô lân cận (ngang/dọc)
        Vector2Int lastPos = paths[activePairIndex].Last();
        if (Vector2Int.Distance(lastPos, cell.coords) == 1f)
        {
            AddToPath(activePairIndex, cell.coords);

            // NẾU CHẠM ĐÍCH -> KHÓA ĐƯỜNG VÀ BẬT GLOW NGAY LẬP TỨC
            var pair = currentLevel.nodePairs[activePairIndex];
            if (cell.coords == pair.endPos || cell.coords == pair.startPos)
            {
                // GỌI HIỆU ỨNG SÁNG RỰC NGAY KHI VỪA CHẠM ĐÍCH!
                GlowPath(activePairIndex);

                activePairIndex = -1; // Ngắt kết nối kéo thả
                CheckWinCondition();
            }
        }
    }

    public void OnCellUp(HackingCell cell)
    {
        if (activePairIndex == -1) return;

        var pair = currentLevel.nodePairs[activePairIndex];
        var path = paths[activePairIndex];

        bool isConnected = (path.Contains(pair.startPos) && path.Contains(pair.endPos));

        if (!isConnected)
        {
            ClearPath(activePairIndex);
        }
        else
        {
            GlowPath(activePairIndex);
            CheckWinCondition();
        }

        activePairIndex = -1;
    }

    void AddToPath(int pIdx, Vector2Int pos)
    {
        if (!paths[pIdx].Contains(pos))
        {
            paths[pIdx].Add(pos);
            // Nếu là ô trống (không phải điểm đầu/cuối), chỉ tô màu đường dây, không đè icon
            if (GetNodePairIndex(pos) == -1)
            {
                allCells[pos.x, pos.y].SetCell(currentLevel.nodePairs[pIdx].pairColor, null);
            }
        }
    }

    // Hàm này sẽ gọi hiệu ứng sáng cho Start, End và toàn bộ đường dây
    void GlowPath(int pIdx)
    {
        // SỬA Ở ĐÂY: Phải lấy màu của cặp dây đó, không được để trắng toát
        Color glowColor = currentLevel.nodePairs[pIdx].pairColor;
        var pair = currentLevel.nodePairs[pIdx];

        // 1. Dùng tọa độ gốc từ Data để đảm bảo KHÔNG sót đầu nào
        allCells[pair.startPos.x, pair.startPos.y].SetGlow(glowColor);
        allCells[pair.endPos.x, pair.endPos.y].SetGlow(glowColor);

        // 2. Cho toàn bộ các ô nằm trên đường dây sáng lên
        foreach (var pos in paths[pIdx])
        {
            allCells[pos.x, pos.y].SetGlow(glowColor);
        }
    }

    void ClearPath(int pIdx)
    {
        var pair = currentLevel.nodePairs[pIdx];

        // 1. Reset 2 đầu Node về trạng thái "Chờ" (Màu xám, Scale 1, Tắt Outline)
        // Hàm SetCell của chúng ta đã có sẵn logic reset scale và isGlowing rồi, rất tiện!
        allCells[pair.startPos.x, pair.startPos.y].SetCell(pair.pairColor, pair.Icon);
        allCells[pair.endPos.x, pair.endPos.y].SetCell(pair.pairColor, pair.Icon);

        // 2. Reset các ô đường dây về màu nền mặc định
        foreach (var pos in paths[pIdx])
        {
            if (GetNodePairIndex(pos) == -1)
                allCells[pos.x, pos.y].SetCell(new Color(0.134f, 0.203f, 0.135f, 1f), null);
        }

        paths[pIdx].Clear();
    }

    bool IsCellOccupied(Vector2Int pos, int currentIdx)
    {
        for (int i = 0; i < paths.Count; i++)
        {
            if (paths[i].Contains(pos)) return true;
        }
        return false;
    }

    public void CheckWinCondition()
    {
        int completed = 0;
        for (int i = 0; i < currentLevel.nodePairs.Count; i++)
        {
            var p = currentLevel.nodePairs[i];
            if (paths[i].Contains(p.startPos) && paths[i].Contains(p.endPos)) completed++;
        }

        if (completed == currentLevel.nodePairs.Count)
        {
            Debug.Log("HACK THÀNH CÔNG!");
            // Gọi logic mở cửa hoặc cấp quyền tại đây
            // CHÍNH LÀ GỌI Ở ĐÂY NÀY BRO!
            if (terminal != null)
            {
                terminal.OnHackSuccess();
            }
        }
    }
}