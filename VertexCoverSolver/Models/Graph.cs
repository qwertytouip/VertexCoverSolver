using System.Collections.Generic;

namespace VertexCoverSolver.Models
{
    public class Graph
    {
        public List<Vertex> Vertices = new List<Vertex>();
        public List<Edge> Edges = new List<Edge>();

        public void AddVertex(Vertex newVertex)
        {
            bool exists = false;
            foreach (Vertex v in Vertices)
            {
                if (v.Id == newVertex.Id)
                {
                    exists = true;
                    break;
                }
            }

            if (exists == false)
            {
                Vertices.Add(newVertex);
            }
        }

        public void AddEdge(Vertex v1, Vertex v2)
        {
            AddVertex(v1);
            AddVertex(v2);

            bool exists = false;
            foreach (Edge e in Edges)
            {
                if ((e.Node1.Id == v1.Id && e.Node2.Id == v2.Id) ||
                    (e.Node1.Id == v2.Id && e.Node2.Id == v1.Id))
                {
                    exists = true;
                    break;
                }
            }

            if (exists == false)
            {
                Edges.Add(new Edge(v1, v2));
            }
        }

        public void RemoveVertex(int id)
        {
            Vertex vertexToRemove = null;
            foreach (Vertex v in Vertices)
            {
                if (v.Id == id)
                {
                    vertexToRemove = v;
                    break;
                }
            }

            if (vertexToRemove != null)
            {
                List<Edge> edgesToRemove = new List<Edge>();
                foreach (Edge e in Edges)
                {
                    if (e.HasVertex(vertexToRemove))
                    {
                        edgesToRemove.Add(e);
                    }
                }

                foreach (Edge e in edgesToRemove)
                {
                    Edges.Remove(e);
                }

                Vertices.Remove(vertexToRemove);
            }
        }

        public void RemoveEdge(int id1, int id2)
        {
            List<Edge> edgesToRemove = new List<Edge>();
            foreach (Edge e in Edges)
            {
                if ((e.Node1.Id == id1 && e.Node2.Id == id2) ||
                    (e.Node1.Id == id2 && e.Node2.Id == id1))
                {
                    edgesToRemove.Add(e);
                }
            }

            foreach (Edge e in edgesToRemove)
            {
                Edges.Remove(e);
            }
        }

        public int GetVertexDegree(Vertex v)
        {
            int degree = 0;
            foreach (Edge e in Edges)
            {
                if (e.HasVertex(v))
                {
                    degree++;
                }
            }
            return degree;
        }

        public Graph Clone()
        {
            Graph copy = new Graph();

            foreach (Vertex v in Vertices)
            {
                copy.AddVertex(new Vertex(v.Id));
            }

            foreach (Edge e in Edges)
            {
                Vertex copyV1 = null;
                Vertex copyV2 = null;

                foreach (Vertex v in copy.Vertices)
                {
                    if (v.Id == e.Node1.Id) copyV1 = v;
                    if (v.Id == e.Node2.Id) copyV2 = v;
                }

                if (copyV1 != null && copyV2 != null)
                {
                    copy.AddEdge(copyV1, copyV2);
                }
            }

            return copy;
        }
    }
}