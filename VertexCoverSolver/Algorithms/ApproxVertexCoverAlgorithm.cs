using System.Collections.Generic;
using System.Diagnostics;
using VertexCoverSolver.Models;

namespace VertexCoverSolver.Algorithms
{
    public class ApproxVertexCoverAlgorithm : IVertexCoverAlgorithm
    {
        public string Name { get { return "Метод Approx-Vertex-Cover"; } }

        public AlgorithmResult Solve(Graph graph)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            List<Vertex> cover = new List<Vertex>();
            Graph workingGraph = graph.Clone();

            while (workingGraph.Edges.Count > 0)
            {
                Edge firstEdge = workingGraph.Edges[0];
                Vertex u = firstEdge.Node1;
                Vertex v = firstEdge.Node2;

                cover.Add(u);
                if (u.Id != v.Id)
                {
                    cover.Add(v);
                }

                workingGraph.RemoveVertex(u.Id);
                workingGraph.RemoveVertex(v.Id);
            }

            timer.Stop();

            AlgorithmResult result = new AlgorithmResult();
            result.Cover = cover;
            result.ExecutionTime = timer.Elapsed;
            return result;
        }
    }
}