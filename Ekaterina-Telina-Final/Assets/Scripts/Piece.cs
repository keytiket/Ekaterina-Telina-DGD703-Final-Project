using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class Piece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Vector2Int[] cells;
    public Vector2Int bounds;
    public Sprite sprite;

    Board board;
    Transform slot;

    public void Init(Board board, Transform slot, Vector2Int[] cells, Sprite sprite, float delay)
    {
        this.board = board;
        this.slot = slot;
        this.cells = cells;
        this.sprite = sprite;
        foreach (var c in cells) bounds = Vector2Int.Max(bounds, c + Vector2Int.one);

        transform.SetParent(slot, false);
        GetComponent<Image>().color = Color.clear; // invisible grab area
        ((RectTransform)transform).sizeDelta = Vector2.one * 5 * board.cellSize;
        foreach (var c in cells)
            board.CreateCell(transform, sprite).rectTransform.anchoredPosition = ((Vector2)c - (Vector2)(bounds - Vector2Int.one) / 2f) * board.cellSize;

        transform.localScale = Vector3.zero;
        transform.DOScale(board.trayScale, 0.3f).SetEase(Ease.OutBack).SetDelay(delay);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        transform.SetParent(board.transform, true);
        transform.SetAsLastSibling();
        transform.DOKill();
        transform.DOScale(1, 0.15f);
        OnDrag(e);
    }

    public void OnDrag(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)board.transform, e.position, e.pressEventCamera, out var p);
        transform.localPosition = p;
        board.Preview(this);
    }

    public void OnEndDrag(PointerEventData e)
    {
        transform.DOKill();
        if (board.TryPlace(this)) { Destroy(gameObject); return; }
        transform.SetParent(slot, true);
        transform.DOLocalMove(Vector3.zero, 0.25f).SetEase(Ease.OutBack);
        transform.DOScale(board.trayScale, 0.25f).SetEase(Ease.OutBack);
    }
}
