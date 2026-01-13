using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    /// <summary>
    /// This is the basic building block of the maze
    /// Each cell has a position in the grid, a GameObject and a script attached to it
    /// </summary>
    public class Cell
    {
        public Vector2 position;
        public GameObject cell;
        public CellScript script;
    }

    public GameObject cellPrefab;
    private GameObject maze;
    private Dictionary<Vector2, Cell> cells = new Dictionary<Vector2, Cell>();
    private List<Cell> unvisitedCells = new List<Cell>();
    private List<Cell> currentPath = new List<Cell>();
    private Cell[] centreCells = new Cell[4];
    private Cell currentCell;
    private Cell randomNeighbor;

    /// <summary>
    /// Create a new cell and add it to the grid
    /// </summary>
    /// <param name="Position"></param>
    /// <param name="cellNumInGrid"></param>
    public void CreateCell(Vector2 position, Vector2 cellNumInGrid)
    {
        var newCell = new Cell
        {
            position = cellNumInGrid,
            cell = Instantiate(cellPrefab, position, cellPrefab.transform.rotation),
        };

        newCell.cell.transform.parent = maze.transform;
        newCell.cell.name = "cell";
        newCell.script = newCell.cell.GetComponent<CellScript>();
        newCell.cell.GetComponent<SpriteRenderer>().enabled = false;

        cells[cellNumInGrid] = newCell;
        unvisitedCells.Add(newCell);
    }

    /// <summary>
    ///  Create a 2x2 center area in the maze where the player begins
    /// </summary>
    public void CreateCentreBlock()
    {
        // Get the 4 centre cells and remove the relevant walls for each cell
        centreCells[0] = cells[new Vector2(10, 6)];
        centreCells[1] = cells[new Vector2(11, 6)];
        centreCells[2] = cells[new Vector2(10, 5)];
        centreCells[3] = cells[new Vector2(11, 5)];

        RemoveWall(centreCells[0], "Down");
        RemoveWall(centreCells[0], "Right");
        RemoveWall(centreCells[1], "Down");
        RemoveWall(centreCells[1], "Left");
        RemoveWall(centreCells[2], "Up");
        RemoveWall(centreCells[2], "Right");
        RemoveWall(centreCells[3], "Up");
        RemoveWall(centreCells[3], "Left");

        // Set current cell to a random centre cell, and remove it from the list of unvisitedCells cells
        var randNum = Random.Range(0, 4);
        currentCell = centreCells[randNum];
        unvisitedCells.Remove(centreCells[randNum]);
    }

    /// <summary>
    /// Generate a maze by visiting neighbors randomly and creating paths by removing cell walls until all cells are visited
    /// If a cell is visited, backtrack to find a new path by way of an unused cell
    /// </summary>
    public void GenerateMaze()
    {
        while (unvisitedCells.Count > 0)
        {
            var unvisitedNeighbours = UnvisitedNeighbours(currentCell);
            if (unvisitedNeighbours.Count > 0)
            {
                randomNeighbor = unvisitedNeighbours[Random.Range(0, unvisitedNeighbours.Count)];
                currentPath.Add(currentCell);
                RemoveNeighborCellWalls(currentCell, randomNeighbor);
                currentCell = randomNeighbor;
                unvisitedCells.Remove(currentCell);
            }
            else if (currentPath.Count > 0)
            {
                currentCell = currentPath[currentPath.Count - 1];
                currentPath.Remove(currentCell);
            }
        }
    }

    /// <summary>
    /// Get unvisitedCells neighbours of current cell
    /// </summary>
    /// <param name="cell"></param>
    /// <returns></returns>
    public List<Cell> UnvisitedNeighbours(Cell cell)
    {
        var neighbours = new List<Cell>();
        // look left, right, up, down
        foreach (Vector2 p in new Vector2[] {new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(0, -1)})
        {
            var possibleNeighborCellPosition = cell.position + p;
            if (cells.ContainsKey(possibleNeighborCellPosition) && unvisitedCells.Contains(cells[possibleNeighborCellPosition]))
            {
                neighbours.Add(cells[possibleNeighborCellPosition]);
            }
        }
        return neighbours;
    }

    /// <summary>
    ///  Remove walls between current cell and neighbour cell
    /// </summary>
    /// <param name="cell"></param>
    /// <param name="neighbor"></param>
    public void RemoveNeighborCellWalls(Cell cell, Cell neighbor)
    {
        // Neighbor is on left
        if (neighbor.position.x < cell.position.x)
        {
            RemoveWall(neighbor, "Right");
            RemoveWall(cell, "Left");
        }
        // Neighbor is on right
        else if (neighbor.position.x > cell.position.x)
        {
            RemoveWall(neighbor, "Left");
            RemoveWall(cell, "Right");
        }
        // Neighbor is above
        else if (neighbor.position.y > cell.position.y)
        {
            RemoveWall(neighbor, "Down");
            RemoveWall(cell, "Up");
        }
        // Neighbor is below
        else if (neighbor.position.y < cell.position.y)
        {
            RemoveWall(neighbor, "Up");
            RemoveWall(cell, "Down");
        }
    }

    /// <summary>
    /// This function is used to remove walls from the cells
    /// </summary>
    /// <param name="script"></param>
    /// <param name="wall"></param>
    public void RemoveWall(Cell cell, string wall)
    {
        if (wall == "Left")
        {
            cell.script.wall_Left.SetActive(false);
        }
        else if (wall == "Right")
        {
            cell.script.wall_Right.SetActive(false);
        }
        else if (wall == "Up")
        {
            cell.script.wall_Up.SetActive(false);
        }
        else if (wall == "Down")
        {
            cell.script.wall_Down.SetActive(false);
        }
    }

    private void Start()
    {
        // I created the cell prefab and found that this size works best for the maze
        float cellSize = 5.830643f;

        // Create maze gameobject
        maze = new GameObject();
        maze.transform.position = Vector2.zero;
        maze.name = "Maze";

        // Create all 200 cells for the maze
        var startPos = new Vector2(-(cellSize * 10) + (cellSize / 2), -(cellSize * 5) + (cellSize / 2));
        var spawnPos = startPos;
        for (int x = 1; x <= 20; x++)
        {
            for (int y = 1; y <= 10; y++)
            {
                CreateCell(spawnPos, new Vector2(x, y));
                spawnPos.y += cellSize;
            }
            spawnPos.y = startPos.y;
            spawnPos.x += cellSize;
        }

        // Generate the maze
        CreateCentreBlock();
        GenerateMaze();

        // Get a random cell from the border of the maze, and remove the relevant wall to create an exit
        Cell borderCell;
        while (true)
        {
            borderCell = cells[new Vector2(Random.Range(1, 21), Random.Range(1, 11))];
            if (borderCell.position.x == 0 || borderCell.position.x == 20 || borderCell.position.y == 0 || borderCell.position.y == 10)
            {
                break;
            }
        }
        if (borderCell.position.x == 0)
        {
            RemoveWall(borderCell, "Left");
        }
        else if (borderCell.position.x == 20)
        {
            RemoveWall(borderCell, "Right");
        }
        else if (borderCell.position.y == 0)
        {
            RemoveWall(borderCell, "Down");
        }
        else
        {
            RemoveWall(borderCell, "Up");
        }
    }
}