using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class RoomData
{
    private List<Door> doors = new();
    private List<Vector2Int> PosAvailables = new();
    private Vector2Int origin = new();
    private int id;
    private Vector2Int size;
    private GameObject roomObj;
    
    public RoomData(GameObject room, int id, Vector2Int size)
    {
        roomObj = room;
        this.id = id;
        this.size = size;
    }

    public bool AddDoor(Door door)
    {
        if(door != null)
        {
            doors.Add(door);
            return true;            
        } else
        {
            return false;
        }
    }

    public Vector2Int GetSize()
    {
        return size;
    }

    public Vector2Int GetOrigin()
    {
        return origin;
    }

    public int GetId()
    {
        return id;
    }

    public GameObject GetPrefab()
    {
        return roomObj;
    }

    public void SetOrigin(Vector2Int pos)
    {
        if(pos != null)
        {
            origin = pos;
        } else
        {
            Debug.Log("Posición nula");
        }
    }

    private void SetPossibleDoors()
    {
        for(int i = 0; i < size.x; i++)
        {
            for(int j = 0; j < size.y; j++)
            {
                if((i == 0 || i == size.x - 1) ^ (j == 0 || j == size.y - 1)) //Solo las posiciones de borde sin esquinas
                {
                    PosAvailables.Add(new Vector2Int(i,j));
                }
            }
        }
    }

    public List<Vector2Int> GetPossibleDoors()
    {
        SetPossibleDoors(); //Temporal
        return PosAvailables;
    }
}
