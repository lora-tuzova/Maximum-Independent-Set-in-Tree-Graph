Graph graph = new Graph();

class Node
{
    public int id;
    public int parent;
    public List<int> children;
}

class Graph
{
    public List<Node> nodes = new List<Node>();

    public Graph(int nodeNumber = 16)
    {
        for (int i = 0; i <= nodeNumber; i++)
        {
            nodes.Add(new Node() { id = i+1 });
        }

        nodes[0].parent = 0;
        nodes[0].children = new List<int> { 2, 3 };

        nodes[1].parent = 1;
        nodes[1].children = new List<int> { 4, 5, 6 };

        nodes[2].parent = 1;
        nodes[2].children = new List<int> { 7, 8 };

        nodes[3].parent = 2;
        nodes[3].children = new List<int> { 9, 10 };

        nodes[4].parent = 2;
        nodes[4].children = new List<int> { };

        nodes[5].parent = 2;
        nodes[5].children = new List<int> { };

        nodes[6].parent = 3;
        nodes[6].children = new List<int> { 13 };

        nodes[7].parent = 3;
        nodes[7].children = new List<int> { 14, 15, 16 };

        nodes[8].parent = 4;
        nodes[8].children = new List<int> { };

        nodes[9].parent = 4;
        nodes[9].children = new List<int> { };

        nodes[12].parent = 7;
        nodes[12].children = new List<int> { };

        nodes[13].parent = 8;
        nodes[13].children = new List<int> { };

        nodes[14].parent = 8;
        nodes[14].children = new List<int> { };

        nodes[15].parent = 8;
        nodes[15].children = new List<int> { };

        var result = ComputeMIST(nodes[0]);
        int mistSize = result.Item1;
        List<int> misNodes = result.Item2;
        Console.WriteLine($"MIS computed! Size equals {mistSize}, nodes in MIS:");
        for ( int i = 0; i < mistSize; i++)
        {
            Console.Write(misNodes[i] + " ");
        }
    }

    private Tuple<int, List<int>> ComputeMIST(Node thisNode)
    {
        int remove = 0;
        List<int> removeList = new List<int>();
        if (thisNode.children.Count > 0) 
            for (int i = 0; i < thisNode.children.Count; i++)
            {
                var result = ComputeMIST(nodes[thisNode.children[i] - 1]);
                remove += result.Item1;
                removeList.AddRange(result.Item2);
            }

        int insert = 1;
        List<int> insertList = new List<int>() { thisNode.id };
        if (thisNode.children.Count > 0)
            for (int i = 0; i < thisNode.children.Count; ++i)
            {
                Node son = nodes[thisNode.children[i] - 1];
                if (son.children.Count > 0)
                {
                    for (int j = 0; j < son.children.Count; j++)
                    { 
                        var result = ComputeMIST(nodes[son.children[j] - 1]); 
                        insert += result.Item1;
                        insertList.AddRange(result.Item2);
                    }
                }
            }

        if (remove > insert)
        {
            return new Tuple<int, List<int>>(remove, removeList);
        }
        else
        {
            return new Tuple<int, List<int>> (insert, insertList);
        }
                
    }
}