using System;
using System.Collections.Generic;
using VertexCoverSolver.Models;

namespace VertexCoverSolver.Algorithms
{
    public class AlgorithmResult
    {
        public List<Vertex> Cover = new List<Vertex>();
        public TimeSpan ExecutionTime;
    }

    public interface IVertexCoverAlgorithm
    {
        string Name { get; }
        AlgorithmResult Solve(Graph graph);
    }
}