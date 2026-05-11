namespace VertexCoverSolver.Models
{
    public class Edge
    {
        public Vertex Node1 { get; set; }
        public Vertex Node2 { get; set; }

        public Edge(Vertex node1, Vertex node2)
        {
            Node1 = node1;
            Node2 = node2;
        }

        public bool HasVertex(Vertex v)
        {
            if (Node1.Id == v.Id || Node2.Id == v.Id)
            {
                return true;
            }
            return false;
        }
    }
}