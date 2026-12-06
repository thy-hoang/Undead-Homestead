/***************************************************************
*file: BaseGridManager.cs
*author: Zoey Yung
*class: CS 4700 – Game Development
*assignment: Final Program - Undead Homestead
*date last modified: 12/5/2026
*
*purpose: This script manages the grid system for the base building 
*feature in the game. It provides functionality to check if a cell 
*or area is available, occupy or release cells, and convert between 
*world and grid coordinates.
****************************************************************/
using System.Collections.Generic;
using UnityEngine;

public class BaseGridManager : MonoBehaviour
{
    [SerializeField] private int gridWidth = 18;
    [SerializeField] private int gridHeight = 12;

    [SerializeField]
    private Vector3Int bottomLeftCell = new Vector3Int(-9, -6, 0);

    private Grid grid;

    private HashSet<Vector3Int> occupiedCells =
        new HashSet<Vector3Int>();

    //function: Awake
    //purpose: This function is called when the script instance is loaded
    private void Awake()
    {
        grid = GetComponent<Grid>();
    }

    //function: isInsideBase
    //purpose: This function checks if a given cell is inside the base grid
    public bool isInsideBase(Vector3Int cell)
    {
        int x = cell.x - bottomLeftCell.x;
        int y = cell.y - bottomLeftCell.y;

        return x >= 0 &&
               x < gridWidth &&
               y >= 0 &&
               y < gridHeight;
    }

    //function: isCellAvailable
    //purpose: This function checks if a given cell is available (inside the base and not
    public bool isCellAvailable(Vector3Int cell)
    {
        return isInsideBase(cell) &&
               !occupiedCells.Contains(cell);
    }

    //function: tryOccupyCell
    //purpose: This function attempts to occupy a given cell if it is available
    public bool tryOccupyCell(Vector3Int cell)
    {
        if (!isCellAvailable(cell))
            return false;

        occupiedCells.Add(cell);
        return true;
    }

    //function: releaseCell
    //purpose: This function releases a given cell, making it available again
    public void releaseCell(Vector3Int cell)
    {
        occupiedCells.Remove(cell);
    }

    //function: IsAreaInsideBase
    //purpose: This function checks if a given area is inside the base grid
    public bool IsAreaInsideBase(
        Vector3Int bottomLeft,
        Vector2Int size)
    {
        if (size.x <= 0 || size.y <= 0)
            return false;

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int cell = bottomLeft +
                    new Vector3Int(x, y, 0);

                if (!isInsideBase(cell))
                    return false;
            }
        }

        return true;
    }

    //function: IsAreaAvailable
    //purpose: This function checks if a given area is available (inside the base and not occupied)
    public bool IsAreaAvailable(
        Vector3Int bottomLeft,
        Vector2Int size)
    {
        if (!IsAreaInsideBase(bottomLeft, size))
            return false;

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int cell = bottomLeft +
                    new Vector3Int(x, y, 0);

                if (occupiedCells.Contains(cell))
                    return false;
            }
        }

        return true;
    }

    //function: tryOccupyArea
    //purpose: This function attempts to occupy a given area if it is available
    public bool tryOccupyArea(
        Vector3Int bottomLeft,
        Vector2Int size)
    {
        if (!IsAreaAvailable(bottomLeft, size))
            return false;

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int cell = bottomLeft +
                    new Vector3Int(x, y, 0);

                occupiedCells.Add(cell);
            }
        }

        return true;
    }

    //function: releaseArea
    //purpose: This function releases a given area, making it available again
    public void releaseArea(
        Vector3Int bottomLeft,
        Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int cell = bottomLeft +
                    new Vector3Int(x, y, 0);

                occupiedCells.Remove(cell);
            }
        }
    }

    //function: WorldToCell
    //purpose: This function converts a world position to a grid cell position
    public Vector3Int WorldToCell(Vector3 worldPosition)
    {
        return grid.WorldToCell(worldPosition);
    }

    //function: CellToWorld
    //purpose: This function converts a grid cell position to a world position
    public Vector3 CellToWorld(Vector3Int cell)
    {
        return grid.GetCellCenterWorld(cell);
    }

    //function: AreaToWorld
    //purpose: This function converts a grid area (defined by bottom-left cell and size) to a world position
    public Vector3 AreaToWorld(
        Vector3Int bottomLeft,
        Vector2Int size)
    {
        Vector3 bottomLeftCenter =
            grid.GetCellCenterWorld(bottomLeft);

        Vector3 topRightCenter =
            grid.GetCellCenterWorld(
                bottomLeft +
                new Vector3Int(size.x - 1, size.y - 1, 0));

        return (bottomLeftCenter + topRightCenter) / 2f;
    }

    //function: TryFindFirstAvailableArea
    //purpose: This function attempts to find the first available area of a given size within the
    public bool TryFindFirstAvailableArea(
    Vector2Int size,
    out Vector3Int bottomLeft)
    {
        for (int x = bottomLeftCell.x;
             x <= bottomLeftCell.x + gridWidth - size.x;
             x++)
        {
            for (int y = bottomLeftCell.y;
                 y <= bottomLeftCell.y + gridHeight - size.y;
                 y++)
            {
                Vector3Int testCell =
                    new Vector3Int(x, y, 0);

                if (IsAreaAvailable(testCell, size))
                {
                    bottomLeft = testCell;
                    return true;
                }
            }
        }

        bottomLeft = Vector3Int.zero;
        return false;
    }
}