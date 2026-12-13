using System.Collections.Generic;
using UnityEngine;

public class RoadGen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    List<List<Vector2>> paths = new List<List<Vector2>>();
    public int num = 10;
    public int new_id = 0;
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
                Vector3 p=step_obj.localToWorldMatrix*new Vector3(0.0f,1.0f-2.0f*t,0.0f);
                paths[i].Add(p);
            }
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
            v = Mathf.Max(1.0f, (paths[i][move_id + 1] - paths[i][move_id]).magnitude);
        }
        return v;
    }
}
