
using UnityEngine;
using UnityEngine.Tilemaps;

public class NebbiaMinimappa : MonoBehaviour
{
    [SerializeField] private Tilemap terreno;
    [SerializeField] private Tilemap nebbia;
    [SerializeField] private TileBase tileNebbia;
    [SerializeField] private Transform giocatore;

    [Header("Esplorazione")]
    [SerializeField] private int raggioVisibilita = 4;

    private Vector3Int ultimaCella;

    private void Start()
    {
        foreach (Vector3Int cella in terreno.cellBounds.allPositionsWithin)
        {
            if (!terreno.HasTile(cella))
                continue;

            Vector3 centro = terreno.GetCellCenterWorld(cella);
            nebbia.SetTile(nebbia.WorldToCell(centro), tileNebbia);
        }

        ultimaCella = nebbia.WorldToCell(giocatore.position);
        ScopriArea(ultimaCella);
    }

    private void Update()
    {
        Vector3Int cella = nebbia.WorldToCell(giocatore.position);

        if (cella == ultimaCella)
            return;

        ultimaCella = cella;
        ScopriArea(cella);
    }

    private void ScopriArea(Vector3Int centro)
    {
        for (int x = -raggioVisibilita; x <= raggioVisibilita; x++)
        {
            for (int y = -raggioVisibilita; y <= raggioVisibilita; y++)
            {
                if (x * x + y * y > raggioVisibilita * raggioVisibilita)
                    continue;

                Vector3Int cella = centro + new Vector3Int(x, y, 0);

                nebbia.SetTile(cella, null);
            }
        }
    }
}
