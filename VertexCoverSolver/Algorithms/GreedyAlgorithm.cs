using System.Collections.Generic;
using System.Diagnostics;
using VertexCoverSolver.Models;

namespace VertexCoverSolver.Algorithms
{
    public class GreedyAlgorithm : IVertexCoverAlgorithm
    {
        public string Name { get { return "Жадібний метод"; } }

        public AlgorithmResult Solve(Graph graph)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            List<Vertex> cover = new List<Vertex>();
            Graph workingGraph = graph.Clone(); 

            while (workingGraph.Edges.Count > 0)
            {
                Vertex maxVertex = null;
                int maxDegree = -1;

                foreach (Vertex v in workingGraph.Vertices)
                {
                    int currentDegree = workingGraph.GetVertexDegree(v);
                    if (currentDegree > maxDegree)
                    {
                        maxDegree = currentDegree;
                        maxVertex = v;
                    }
                }

                if (maxVertex != null)
                {
                    cover.Add(maxVertex);
                    workingGraph.RemoveVertex(maxVertex.Id); 
                }
            }

            timer.Stop();

            AlgorithmResult result = new AlgorithmResult();
            result.Cover = cover;
            result.ExecutionTime = timer.Elapsed;
            return result;
        }
    }
}