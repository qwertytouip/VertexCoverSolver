namespace VertexCoverSolver.Models
{
    public class Vertex
    {
        public int Id { get; set; }

        public Vertex(int id)
        {
            Id = id;
        }

        public override bool Equals(object obj)
        {
            if (obj is Vertex)
            {
                Vertex other = (Vertex)obj;
                if (this.Id == other.Id)
                {
                    return true;
                }
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}