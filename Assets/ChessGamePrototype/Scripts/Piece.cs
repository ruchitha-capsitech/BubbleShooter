using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
public class Piece : MonoBehaviour
{
    public PieceType type;
    public int row;
    public int col;
    public float moveInterval = 0.6f; // seconds between moves

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = GenerateCircleSprite(16);
        sr.sortingOrder = 2;

        transform.position = new Vector3(col, row, 0);

        // Mark initial tile covered
        var t = BoardController.Instance.GetTile(row, col);
        if (t != null)
        {
            t.hasPiece = true;
            t.SetCovered();
        }

        StartCoroutine(AutoMove());
    }

    Sprite GenerateCircleSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f - 0.5f, size / 2f - 0.5f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, d <= size / 2f - 1 ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
    }

   IEnumerator AutoMove()
{
    // Mark initial tile
    Tile startTile = BoardController.Instance.GetTile(row, col);
    if (startTile != null)
    {
        startTile.hasPiece = true;
        startTile.SetCovered();
    }

    while (true)
    {
        yield return new WaitForSeconds(moveInterval);

        // Get possible moves
        List<Tile> valid = GetValidMoves();
        if (valid.Count == 0) continue;

        // Choose random move
        Tile next = valid[Random.Range(0, valid.Count)];

        // Remove flag from old tile
        Tile current = BoardController.Instance.GetTile(row, col);
        if (current != null)
            current.hasPiece = false;

        // Update piece position
        row = next.row;
        col = next.col;
        transform.position = new Vector3(col, row, 0);

        // **THIS IS WHERE YOU PUT IT**
        next.hasPiece = true;
        next.SetCovered();           // tile becomes white permanently
    }
}


    List<Tile> GetValidMoves()
    {
        List<Tile> moves = new List<Tile>();
        switch (type)
        {
            case PieceType.Pawn:
                AddIfValid(moves, row + 1, col);
                break;
            case PieceType.Knight:
                int[,] k = { { 1, 2 }, { 2, 1 }, { -1, 2 }, { -2, 1 }, { 1, -2 }, { 2, -1 }, { -1, -2 }, { -2, -1 } };
                for (int i = 0; i < 8; i++) AddIfValid(moves, row + k[i, 0], col + k[i, 1]);
                break;
            case PieceType.Bishop:
                LineMoves(moves, 1, 1);
                LineMoves(moves, 1, -1);
                LineMoves(moves, -1, 1);
                LineMoves(moves, -1, -1);
                break;
            case PieceType.Rook:
                LineMoves(moves, 1, 0);
                LineMoves(moves, -1, 0);
                LineMoves(moves, 0, 1);
                LineMoves(moves, 0, -1);
                break;
            case PieceType.Queen:
                LineMoves(moves, 1, 0);
                LineMoves(moves, -1, 0);
                LineMoves(moves, 0, 1);
                LineMoves(moves, 0, -1);
                LineMoves(moves, 1, 1);
                LineMoves(moves, 1, -1);
                LineMoves(moves, -1, 1);
                LineMoves(moves, -1, -1);
                break;
        }
        return moves;
    }

    void LineMoves(List<Tile> moves, int dr, int dc)
    {
        int r = row + dr;
        int c = col + dc;
        while (true)
        {
            Tile t = BoardController.Instance.GetTile(r, c);
            if (t == null) break;
            moves.Add(t);
            r += dr; c += dc;
        }
    }

    void AddIfValid(List<Tile> moves, int r, int c)
    {
        Tile t = BoardController.Instance.GetTile(r, c);
        if (t != null) moves.Add(t);
    }
}
