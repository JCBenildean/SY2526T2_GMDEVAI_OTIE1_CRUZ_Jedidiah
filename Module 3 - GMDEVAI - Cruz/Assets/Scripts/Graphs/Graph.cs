using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Graph
{
	List<Edge>	edges = new List<Edge>();
	List<Node>	nodes = new List<Node>();
	List<Node> pathList = new List<Node>();   
	
	public Graph(){}
	
	public void AddNode(GameObject id, bool removeRenderer = true, bool removeCollider = true, bool removeId = true)
	{
		Node node = new Node(id);
		nodes.Add(node);
		
		//remove colliders and mesh renderer
		if(removeCollider)
			GameObject.Destroy(id.GetComponent<Collider>());
		if(removeRenderer)
			GameObject.Destroy(id.GetComponent<Renderer>());
		if(removeId)
		{
			TextMesh[] textms = id.GetComponentsInChildren<TextMesh>() as TextMesh[];

        	foreach (TextMesh tm in textms)	
				GameObject.Destroy(tm.gameObject);
		}
	}
	
	public void AddEdge(GameObject fromNode, GameObject toNode)
	{
		Node from = findNode(fromNode);
		Node to = findNode(toNode);
		
		if(from != null && to != null)
		{
			Edge e = new Edge(from, to);
			edges.Add(e);
			from.edgelist.Add(e);
		}	
	}
	
	Node findNode(GameObject id)
	{
		foreach (Node n in nodes) 
		{
			if(n.getId() == id)
				return n;
		}
		return null;
	}
	
	
	public int getPathLength()
	{
		return pathList.Count;	
	}
	
	public GameObject getPathPoint(int index)
	{
		return pathList[index].id;
	}
	
	public void printPath()
	{
		foreach(Node n in pathList)
		{	
			Debug.Log(n.id.name);	
		}
	}
	
	
	public bool AStar(GameObject startId, GameObject endId)
	{
	  	Node start = findNode(startId);
	  	Node end = findNode(endId);
	  
	  	if(start == null || end == null)
	  	{
	  		return false;	
	  	}
	  	
	  	List<Node>	open = new List<Node>();
	  	List<Node>	closed = new List<Node>();
	  	float tentative_g_score= 0;
	  	bool tentative_is_better;
	  	
	  	start.g = 0;
	  	start.h = distance(start,end);
	  	start.f = start.h;
	  	open.Add(start);
	  	
	  	while(open.Count > 0)
	  	{
	  		int i = lowestF(open);
			Node thisnode = open[i];
			if(thisnode.id == endId)  //path found
			{
				reconstructPath(start,end);
				return true;	
			} 	
			
			open.RemoveAt(i);
			closed.Add(thisnode);
			
			Node neighbour;
			foreach(Edge e in thisnode.edgelist)
			{
				neighbour = e.endNode;
				neighbour.g = thisnode.g + distance(thisnode,neighbour);
				
				if (closed.IndexOf(neighbour) > -1)
					continue;
				
				tentative_g_score = thisnode.g + distance(thisnode, neighbour);
				
				if( open.IndexOf(neighbour) == -1 )
				{
					open.Add(neighbour);
					tentative_is_better = true;	
				}
				else if (tentative_g_score < neighbour.g)
				{
					tentative_is_better = true;	
				}
				else
					tentative_is_better = false;
					
				if(tentative_is_better)
				{
					neighbour.cameFrom = thisnode;
					neighbour.g = tentative_g_score;
					neighbour.h = distance(thisnode,end);
					neighbour.f = neighbour.g + neighbour.h;	
				}
			}
  	
	  	}
		
		return false;	
	}

	/// <summary>
	/// Builds multiple path lists so multiple tanks can move independently
	/// </summary>
	/// <param name="startId"></param>
	/// <param name="endId"></param>
	/// <returns></returns>
    public List<GameObject> AStarList(GameObject startId, GameObject endId)
    {
        Node start = findNode(startId);
        Node end = findNode(endId);

        if (start == null || end == null)
            return null;

        var open = new List<Node>();
        var closed = new HashSet<Node>();

        var cameFrom = new Dictionary<Node, Node>();
        var gScore = new Dictionary<Node, float>();
        var fScore = new Dictionary<Node, float>();

        foreach (Node n in nodes)
        {
            gScore[n] = float.PositiveInfinity;
            fScore[n] = float.PositiveInfinity;
        }

        gScore[start] = 0;
        fScore[start] = distance(start, end);

        open.Add(start);

        while (open.Count > 0)
        {
            Node current = open[lowestF(open, fScore)];
            if (current == end)
                return ReconstructPath(cameFrom, start, end);

            open.Remove(current);
            closed.Add(current);

            foreach (Edge e in current.edgelist)
            {
                Node neighbor = e.endNode;
                if (closed.Contains(neighbor)) continue;

                float tentativeG = gScore[current] + distance(current, neighbor);
                if (tentativeG < gScore[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    fScore[neighbor] = tentativeG + distance(neighbor, end);

                    if (!open.Contains(neighbor))
                        open.Add(neighbor);
                }
            }
        }

        return null; 
    }

	/// <summary>
	/// Returns ordered path from start to end
	/// </summary>
	/// <param name="cameFrom"></param>
	/// <param name="start"></param>
	/// <param name="end"></param>
	/// <returns></returns>
    private List<GameObject> ReconstructPath(Dictionary<Node, Node> cameFrom, Node start, Node end)
    {
        var path = new List<GameObject>();
        Node current = end;
        path.Insert(0, current.id);

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, current.id);
        }

        return path;
    }

    public void reconstructPath(Node startId, Node endId)
	{
		pathList.Clear();
		pathList.Add(endId);
		
		var p = endId.cameFrom;
		while(p != startId && p != null)
		{
			pathList.Insert(0,p);
			p = p.cameFrom;	
		}
		pathList.Insert(0,startId);
	}
	
    float distance(Node a, Node b)
    {
	  float dx = a.xPos - b.xPos;
	  float dy = a.yPos - b.yPos;
	  float dz = a.zPos - b.zPos;
	  float dist = dx*dx + dy*dy + dz*dz;
	  return( dist );
    }

    int lowestF(List<Node> l)
    {
	  float lowestf = 0;
	  int count = 0;
	  int iteratorCount = 0;
	  	  
	  for (int i = 0; i < l.Count; i++)
	  {
	  	if(i == 0)
	  	{	
	  		lowestf = l[i].f;
	  		iteratorCount = count;
	  	}
	  	else if( l[i].f <= lowestf )
	  	{
	  		lowestf = l[i].f;
	  		iteratorCount = count;	
	  	}
	  	count++;
	  }
	  return iteratorCount;
    }

    int lowestF(List<Node> l, Dictionary<Node, float> fScore)
    {
        float lowestf = float.PositiveInfinity;
        int bestIndex = 0;

        for (int i = 0; i < l.Count; i++)
        {
            float f = fScore[l[i]];
            if (f < lowestf)
            {
                lowestf = f;
                bestIndex = i;
            }
        }
        return bestIndex;
    }


    public void debugDraw()
    {
      	//draw edges
    	for (int i = 0; i < edges.Count; i++)
	  	{
    		Debug.DrawLine(edges[i].startNode.id.transform.position, edges[i].endNode.id.transform.position, Color.red);
    		
	  	}
	  	//draw directions
	  	for (int i = 0; i < edges.Count; i++)
	  	{
	  		Vector3 to = (edges[i].startNode.id.transform.position - edges[i].endNode.id.transform.position) * 0.05f;
    		Debug.DrawRay(edges[i].endNode.id.transform.position, to, Color.blue);
    	}
    }
	
}
