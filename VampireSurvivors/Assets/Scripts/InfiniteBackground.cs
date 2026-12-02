
using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    [Header("Referências")]
    public Transform player;
    public Sprite groundSprite;
    public Camera mainCamera;

    [Header("Configurações")]
    public Vector2 tileScale = Vector2.one;
    public int sortingOrder = -10;

    private GameObject[,] tiles;

    private float tileWidth;
    private float tileHeight;

    private int columns;
    private int rows;

    private Vector2Int currentGridPosition;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (player == null || groundSprite == null || mainCamera == null)
        {
            Debug.LogError("Configure as referências do InfiniteBackground!");
            enabled = false;
            return;
        }

        // Calcula o tamanho de cada bloco
        tileWidth = groundSprite.bounds.size.x * tileScale.x;
        tileHeight = groundSprite.bounds.size.y * tileScale.y;

        if (tileWidth <= 0 || tileHeight <= 0)
        {
            Debug.LogError("Tamanho inválido do bloco!");
            enabled = false;
            return;
        }

        // Calcula quantos blocos são necessários
        columns = Mathf.CeilToInt(
            (mainCamera.orthographicSize * 2 * mainCamera.aspect) / tileWidth
        ) + 2;

        rows = Mathf.CeilToInt(
            (mainCamera.orthographicSize * 2) / tileHeight
        ) + 2;

        tiles = new GameObject[columns, rows];

        // Cria os blocos
        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                GameObject tile = new GameObject("Ground Tile");

                tile.transform.SetParent(transform);
                tile.transform.localScale = new Vector3(
                    tileScale.x,
                    tileScale.y,
                    1f
                );

                SpriteRenderer renderer = tile.AddComponent<SpriteRenderer>();
                renderer.sprite = groundSprite;
                renderer.sortingOrder = sortingOrder;

                tiles[x, y] = tile;
            }
        }

        UpdateTiles(true);
    }

    void Update()
    {
        UpdateTiles(false);
    }

    void UpdateTiles(bool forceUpdate)
    {
        Vector2Int newGridPosition = new Vector2Int(
            Mathf.FloorToInt(player.position.x / tileWidth),
            Mathf.FloorToInt(player.position.y / tileHeight)
        );

        if (!forceUpdate && newGridPosition == currentGridPosition)
            return;

        currentGridPosition = newGridPosition;

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                float posX = (currentGridPosition.x + x - columns / 2) * tileWidth;
                float posY = (currentGridPosition.y + y - rows / 2) * tileHeight;

                tiles[x, y].transform.position = new Vector3(
                    posX,
                    posY,
                    0f
                );
            }
        }
    }
}
