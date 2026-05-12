using System;

namespace GameDatabase.Model
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; } 
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public string Developer { get; set; }

        public override string ToString()
        {
            return $"{Title} ({ReleaseYear}) - {Genre}";
        }
    }
}