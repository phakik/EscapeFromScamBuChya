using UnityEngine;
using System.Collections.Generic;

public class PipePuzzleManager : MonoBehaviour
{
    public static PipePuzzleManager Instance;
    public PipeTileUI[,] grid;
    public int width, height;
    public Vector2Int startPos;
    public Vector2Int endPos;

    public Color normalColor = Color.white;
    public Color waterColor = Color.cyan;
    public Color endPointColor = Color.yellow; // Màu cho 2 đầu

    void Awake() => Instance = this;

    public void CheckWin()
    {
        if (grid == null) return;

        // 1. Reset màu (Giữ highlight cho 2 đầu)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (new Vector2Int(x, y) == startPos || new Vector2Int(x, y) == endPos)
                    grid[x, y].SetColor(endPointColor);
                else
                    grid[x, y].SetColor(normalColor);
            }
        }

        // 2. Tìm đường (BFS)
        HashSet<Vector2Int> connected = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        queue.Enqueue(startPos);
        connected.Add(startPos);

        while (queue.Count > 0)
        {
            Vector2Int curr = queue.Dequeue();

            // Đổi màu nước (trừ 2 điểm đầu cuối đã có màu riêng)
            if (curr != startPos && curr != endPos)
                grid[curr.x, curr.y].SetColor(waterColor);

            // Kiểm tra 4 hướng
            CheckNeighbor(curr, Vector2Int.left, 0, 2, queue, connected);  // Trái
            CheckNeighbor(curr, Vector2Int.up, 1, 3, queue, connected);    // Trên
            CheckNeighbor(curr, Vector2Int.right, 2, 0, queue, connected); // Phải
            CheckNeighbor(curr, Vector2Int.down, 3, 1, queue, connected);  // Dưới
        }

        if (connected.Contains(endPos))
        {
            Solve();
        }
    }
    private void Solve()
    {
        ObserverEventBus.Publish(new PromptOverrideEvent("STORAGE ROOM UNLOCKED", 2f));

        // GỌI HÀM THOÁT TỪ BRIDGE 3D
        if (PipePuzzleInteractable.Instance != null)
        {
            PipePuzzleInteractable.Instance.UnlockOnSovled();
            // Chờ 1 giây cho người chơi thấy nước chảy rồi mới thoát
            Invoke(nameof(CallExit), 1f);
        }
    }
    // Thêm hàm này vào cuối file PipePuzzleManager
    public void ScrambleBoard()
    {
        if (grid == null) return;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Bỏ qua điểm đầu và điểm cuối
                Vector2Int pos = new Vector2Int(x, y);
                if (pos != startPos && pos != endPos)
                {
                    // Quay ngẫu nhiên từ 1 đến 3 lần (90, 180, hoặc 270 độ)
                    int randRots = Random.Range(1, 4);
                    for (int i = 0; i < randRots; i++)
                    {
                        // Truyền 'false' để nó không gọi CheckWin() liên tục gây lag
                        grid[x, y].RotateTile(false);
                    }
                }
            }
        }

        // Sau khi xáo trộn xong tất cả mới kiểm tra lại đường nước 1 lần
        CheckWin();
    }

    private void CallExit()
    {
        PipePuzzleInteractable.Instance.ExitPuzzle();
    }
    void CheckNeighbor(Vector2Int curr, Vector2Int dir, int currSide, int neighSide, Queue<Vector2Int> q, HashSet<Vector2Int> v)
    {
        Vector2Int next = curr + dir;

        // 1. Kiểm tra giới hạn mảng
        if (next.x < 0 || next.x >= width || next.y < 0 || next.y >= height) return;

        if (!v.Contains(next))
        {
            PipeTileUI currTile = grid[curr.x, curr.y];
            PipeTileUI nextTile = grid[next.x, next.y];

            // 2. Debug log để xem tại sao không nối được
            bool canExit = currTile.connectors[currSide];
            bool canEnter = nextTile.connectors[neighSide];

            if (canExit && canEnter)
            {
                v.Add(next);
                q.Enqueue(next);
            }
            else if (canExit || canEnter)
            {
                // Nếu một bên mở mà bên kia đóng, log ra để bắt lỗi hướng
                // Debug.Log($"Kẹt tại {curr} hướng {dir}: Exit={canExit}, Entry={canEnter}");
            }
        }
    }
}