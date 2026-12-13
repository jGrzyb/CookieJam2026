using System.Collections.Generic;
using UnityEngine;

public class RoadGen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    List<List<Vector2>> paths = new List<List<Vector2>>();
    public int num = 10;
    public int new_id = 0;
    public List<EnemyMovement> road_users;
    public int get_new_id()
    {
        int res = new_id;
        new_id = (new_id+ 1)% num;
        return res;
    }
    
    void Start()
    {
        for (int i = 0; i < num; i++)
        {
            paths.Add(new List<Vector2>()); 
        }


        int steps=transform.childCount;
        for(int step_id = 0; step_id < steps; step_id += 1)
        {
            Transform step_obj= transform.GetChild(step_id);   
            for (int i = 0; i < num; i++)
            {
                float t = (float)i/(float)num;
                Vector3 p=step_obj.localToWorldMatrix*new Vector4(0.0f,0.5f-t,0.0f,1.0f);
                // Debug.Log(p);
                paths[i].Add(p);
            }
        }
        for (int i = 0; i < num; i++)
        {
            var t = "PATH_";
            foreach(Vector2 p in paths[i])
            {
                t += p.ToString() + "_";
            }
            Debug.Log(t);
        }


    }

    public Vector3 get_point(int player_id,int move_id)
    {
        return paths[player_id][move_id];
    }

    public float distance(int move_id)
    {
        if (move_id >= transform.childCount)
        {
            return 10.0f;
        }
        float v = 0.0f;
        for (int i = 0; i < num; i++)
        {
            v = Mathf.Max(v, (paths[i][move_id + 1] - paths[i][move_id]).magnitude);
        }
        return v;
    }
}
