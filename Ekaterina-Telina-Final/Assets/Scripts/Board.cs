using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;

public class Board : MonoBehaviour
{
    const int Size = 12;

    // One group per tile sprite: '#' = cell, '.' = gap, '|' = next row (top to bottom)
    static readonly string[][] Shapes =
    {
        new[] { "#" },
        new[] { "##", "#|#" },
        new[] { "###", "#|#|#" },
        new[] { "####", "#|#|#|#" },
        new[] { "##|##" },
        new[] { "###|###|###" },
        new[] { "##|#.", "##|.#", "#.|##", ".#|##" },
        new[] { "###|#..|#..", "###|..#|..#", "#..|#..|###", "..#|..#|###" },
    };

    public RectTransform grid;
    public Transform[] slots;
    public Sprite emptySprite;
    public Sprite[] tileSprites;
    public Color emptyColor = new Color(0.1f, 0.25f, 0.3f, 0.55f);
    public float cellSize = 56, trayScale = 0.55f;
    public GameOverPanel gameOver;
    public UnityEvent<int> onScoreChanged;

    public int Score { get; private set; }

    readonly Image[,] cells = new Image[Size, Size];
    readonly bool[,] filled = new bool[Size, Size];
    readonly List<Vector2Int> preview = new List<Vector2Int>();
    readonly List<Piece> tray = new List<Piece>();

    void Start()
    {
        for (int x = 0; x < Size; x++)
        for (int y = 0; y < Size; y++)
        {
            var cell = cells[x, y] = CreateCell(grid, emptySprite);
            cell.color = emptyColor;
            cell.rectTransform.anchoredPosition = new Vector2(x - (Size - 1) / 2f, y - (Size - 1) / 2f) * cellSize;
            cell.transform.localScale = Vector3.zero;
            cell.transform.DOScale(1, 0.3f).SetEase(Ease.OutBack).SetDelay((x + y) * 0.02f);
        }
        Refill();
    }

    public Image CreateCell(Transform parent, Sprite sprite)
    {
        var cell = new GameObject("Cell", typeof(Image)).GetComponent<Image>();
        cell.transform.SetParent(parent, false);
        cell.rectTransform.sizeDelta = Vector2.one * cellSize * 0.96f;
        cell.sprite = sprite;
        cell.raycastTarget = false;
        return cell;
    }

    void Refill()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            int group = Random.Range(0, Shapes.Length);
            var piece = new GameObject("Piece", typeof(Image), typeof(Piece)).GetComponent<Piece>();
            piece.Init(this, slots[i], Parse(Shapes[group][Random.Range(0, Shapes[group].Length)]), tileSprites[group], i * 0.08f);
            tray.Add(piece);
        }
    }

    static Vector2Int[] Parse(string shape)
    {
        var rows = shape.Split('|');
        var result = new List<Vector2Int>();
        for (int r = 0; r < rows.Length; r++)
        for (int c = 0; c < rows[r].Length; c++)
            if (rows[r][c] == '#') result.Add(new Vector2Int(c, rows.Length - 1 - r));
        return result.ToArray();
    }

    Vector2Int Origin(Piece piece)
    {
        Vector2 pos = grid.InverseTransformPoint(piece.transform.position) / cellSize;
        return Vector2Int.RoundToInt(pos + (Vector2)(Vector2Int.one * Size - piece.bounds) / 2f);
    }

    bool Fits(Piece piece, Vector2Int origin)
    {
        foreach (var c in piece.cells)
        {
            var p = origin + c;
            if (p.x < 0 || p.y < 0 || p.x >= Size || p.y >= Size || filled[p.x, p.y]) return false;
        }
        return true;
    }

    bool FitsAnywhere(Piece piece)
    {
        for (int x = 0; x < Size; x++)
        for (int y = 0; y < Size; y++)
            if (Fits(piece, new Vector2Int(x, y))) return true;
        return false;
    }

    void Paint(Vector2Int p, Sprite sprite, Color color)
    {
        var cell = cells[p.x, p.y];
        cell.transform.DOComplete();
        cell.sprite = sprite;
        cell.color = color;
    }

    void ClearPreview()
    {
        foreach (var p in preview) Paint(p, emptySprite, emptyColor);
        preview.Clear();
    }

    public void Preview(Piece piece)
    {
        ClearPreview();
        var origin = Origin(piece);
        if (!Fits(piece, origin)) return;
        foreach (var c in piece.cells)
        {
            preview.Add(origin + c);
            Paint(origin + c, piece.sprite, new Color(1, 1, 1, 0.4f));
        }
    }

    public bool TryPlace(Piece piece)
    {
        ClearPreview();
        var origin = Origin(piece);
        if (!Fits(piece, origin)) return false;

        foreach (var c in piece.cells)
        {
            var p = origin + c;
            filled[p.x, p.y] = true;
            Paint(p, piece.sprite, Color.white);
            cells[p.x, p.y].transform.DOPunchScale(Vector3.one * 0.2f, 0.25f);
        }
        AddScore(piece.cells.Length);
        ClearLines();

        tray.Remove(piece);
        if (tray.Count == 0) Refill();
        if (!tray.Exists(FitsAnywhere)) DOVirtual.DelayedCall(0.5f, gameOver.Show);
        return true;
    }

    void ClearLines()
    {
        var clear = new HashSet<Vector2Int>();
        int lines = 0;
        for (int i = 0; i < Size; i++)
        {
            bool row = true, col = true;
            for (int j = 0; j < Size; j++) { row &= filled[j, i]; col &= filled[i, j]; }
            if (row) { lines++; for (int j = 0; j < Size; j++) clear.Add(new Vector2Int(j, i)); }
            if (col) { lines++; for (int j = 0; j < Size; j++) clear.Add(new Vector2Int(i, j)); }
        }

        foreach (var p in clear)
        {
            filled[p.x, p.y] = false;
            var cell = cells[p.x, p.y];
            cell.transform.DOComplete();
            cell.transform.DOScale(0, 0.3f).SetEase(Ease.InBack).SetDelay((p.x + p.y) * 0.015f)
                .OnComplete(() => { cell.sprite = emptySprite; cell.color = emptyColor; cell.transform.localScale = Vector3.one; });
        }
        if (lines > 0) AddScore(lines * (lines + 1) * 5);
    }

    void AddScore(int amount)
    {
        Score += amount;
        onScoreChanged.Invoke(Score);
    }
}
