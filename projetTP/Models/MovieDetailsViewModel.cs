namespace projetTP.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = null!;
        public List<MovieReview> Reviews { get; set; } = new List<MovieReview>();
        public double AverageRating { get; set; }
    }
}