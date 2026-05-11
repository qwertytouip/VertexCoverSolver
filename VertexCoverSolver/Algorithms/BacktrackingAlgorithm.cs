using System;
using System.Collections.Generic;
using System.Diagnostics;
using VertexCoverSolver.Models;

namespace VertexCoverSolver.Algorithms
{
    public class BacktrackingAlgorithm : IVertexCoverAlgorithm
    {
        public string Name { get { return "Пошук з поверненням"; } }

        private int minCoverSize;
        private List<Vertex> bestCover;

        public AlgorithmResult Solve(Graph graph)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            minCoverSize = int.MaxValue;
            bestCover = new List<Vertex>();
            List<Vertex> currentCover = new List<Vertex>();

            FindMinCover(graph.Edges, currentCover);

            timer.Stop();

            AlgorithmResult result = new AlgorithmResult();
            result.Cover = bestCover;
            result.ExecutionTime = timer.Elapsed;
            return result;
        }

        private void FindMinCover(List<Edge> edges, List<Vertex> currentCover)
        {
            if (currentCover.Count >= minCoverSize)
            {
                return;
            }

            Edge uncoveredEdge = null;
            foreach (Edge e in edges)
            {
                bool isCovered = false;

                foreach (Vertex v in currentCover)
                {
                    if (e.HasVertex(v))
                    {
                        isCovered = true;
                        break;
                    }
                }

                if (isCovered == false)
                {
                    uncoveredEdge = e;
                    break; 
                }
            }

            if (uncoveredEdge == null)
            {
                if (currentCover.Count < minCoverSize)
                {
                    minCoverSize = currentCover.Count;
                    bestCover = new List<Vertex>();
                    foreach (Vertex v in currentCover)
                    {
                        bestCover.Add(v);
                    }
                }
                return;
            }

            currentCover.Add(uncoveredEdge.Node1);
            FindMinCover(edges, currentCover); 
            currentCover.RemoveAt(currentCover.Count - 1); 

            currentCover.Add(uncoveredEdge.Node2);
            FindMinCover(edges, currentCover);
            currentCover.RemoveAt(currentCover.Count - 1);
        }
    }
}