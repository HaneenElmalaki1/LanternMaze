using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    public float cellSize = 3f;
    public float wallHeight = 3.5f;
    public Material wallMaterial;

    // # = wall, . = path, S = start, C = crystal (later), G = gate
    string[] map =
    {
        "#####################",
        "#S#.......#...#.....#",
        "#.###.###.#.#.#.###.#",
        "#...#.......#....C#.#",
        "###.#.#####.#######.#",
        "#C#.#.#...#.......#.#",
        "#.#.#.#.#.#.###.#.#.#",
        "#.#.....#...#.......#",
        "#.###.#######.#####.#",
        "#.......#...#...#...#",
        "#.###.###.#.###.#.#.#",
        "#...#.............#.#",
        "###.#.###.###.###.#.#",
        "#...#.......#.....#C#",
        "#.#####.###.#.#####.#",
        "#.#.....#C#.#.......#",
        "#.#.#####.#.#####.###",
        "#.#.....#...#.......#",
        "#.#.#.###.###.#.###.#",
        "#...#..........C#...G",
        "#####################",
    };

    void Start()
    {
        BuildMaze();
        PlaceFloor();
    }

    // Converts a map cell (column, row) to a world position
    Vector3 CellToWorld(int col, int row)
    {
        return new Vector3(col * cellSize, 0f, -row * cellSize);
    }

    void BuildMaze()
    {
        GameObject walls = new GameObject("Walls");
        walls.transform.parent = transform;

        for (int row = 0; row < map.Length; row++)
        {
            for (int col = 0; col < map[row].Length; col++)
            {
                char c = map[row][col];
                Vector3 pos = CellToWorld(col, row);

                if (c == '#' || c == 'G')
                {
                    GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.name = (c == 'G') ? "Gate" : "Wall";
                    wall.transform.parent = walls.transform;
                    wall.transform.position = pos + new Vector3(0f, wallHeight / 2f, 0f);
                    wall.transform.localScale = new Vector3(cellSize, wallHeight, cellSize);

                    if (wallMaterial != null)
                    {
                        wall.GetComponent<Renderer>().material = wallMaterial;
                    }

                    if (c == 'G')
                    {
                        wall.GetComponent<Renderer>().material.SetColor("_BaseColor", new Color(1f, 0.8f, 0.3f));
                        wall.AddComponent<GateController>();
                    }
                }
                else if (c == 'S')
                {
                    PlacePlayer(pos);
                }
            }
        }
    }

    void PlacePlayer(Vector3 pos)
    {
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            player.transform.position = pos + new Vector3(0f, 1f, 0f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
    }

    void PlaceFloor()
    {
        GameObject floor = GameObject.Find("Plane");
        if (floor == null) return;

        float width = (map[0].Length - 1) * cellSize;
        float depth = (map.Length - 1) * cellSize;

        floor.transform.position = new Vector3(width / 2f, 0f, -depth / 2f);
        floor.transform.localScale = new Vector3((width + 10f) / 10f, 1f, (depth + 10f) / 10f);
    }
}