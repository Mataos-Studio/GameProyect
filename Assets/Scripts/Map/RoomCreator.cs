using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class RoomCreator : MonoBehaviour
{
    private const int MapSize = 100;
    private int nOfRooms = 2;
    private int[,] roomMap = new int[MapSize,MapSize];
    private List<int> roomList = new();
    [SerializeField] private RoomListData roomListData;
    private int seed = 0; //Valor temporal
    private System.Random rng;

    private const int roomZ = 0;
    private Quaternion rot = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RngSetUp();
        roomListData.RoomListDataInitializer();
        Vector2Int pos = new Vector2Int(rng.Next(40,60),rng.Next(40,60));
        RoomData room0 = CreateRoom(pos, 1);
        GameObject rObj0 = Instantiate(room0.GetPrefab(), V2ToV3(pos), rot);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public RoomData CreateRoom(Vector2Int pos, int id)
    {
        RoomData result = roomListData.GetRoomData(id);
        
        if(RoomFits(pos, pos+result.GetSize()))
        {
            result.SetOrigin(pos);
            SetRoom(result);
        }
        else
        {
            UnityEngine.Debug.Log("Room doesn't fit");
        }
        return result;
    }

    private bool RoomFits(Vector2Int startPos, Vector2Int endPos)
    {
        bool result = true;
        for(int i = startPos.x; i < endPos.x; i++)
        {
            for(int j = startPos.y; j < endPos.y; j++)
            {
                if(roomMap[i,j] != 0)
                {
                    result = false;
                    return result;
                }
            }
        }
        return result;
    }

    private void SetRoom(RoomData room)
    {
        Vector2Int startPos = room.GetOrigin();
        Vector2Int endPos = startPos + room.GetSize();
        int id = room.GetId();
        for(int i = startPos.x; i < endPos.x; i++)
        {
            for(int j = startPos.y; j < endPos.y; j++)
            {
                roomMap[i,j] = id;
            }
        }
        roomList.Add(id);
    }

    private Vector3 V2ToV3(Vector2Int v)
    {
        Vector3 result;
        if(v != null)
        {
            //Para una vista desde arriba alternamos los valores de y/Z (en unity Y es vertical en 3D)
            result = new Vector3(v.x, roomZ, v.y);
        } else
        {
            result = new Vector3(0,0,0);
            UnityEngine.Debug.Log("Vector2 no válido");
        }
        return result;
    }

    private void RngSetUp()
    {
        if(seed == 0)
        {
            seed = Environment.TickCount;
        }
        rng = new System.Random(seed);
    }
    
    public void SetSeed(int s)
    {
        seed = s;
    }

    public int GetSeed()
    {
        return seed;
    }
}
