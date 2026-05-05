namespace project1
{
    internal class Program
    {
        #region Movie
        class Movie
        {
            public string Title { get; set; }
            public string Genre { get; set; }
            private int rating;
            public int Rating
            {
                get { return rating; }
                set
                {
                    if (value < 1 || value > 10)
                        throw new Exception("Rating must be between 1 and 10");

                    rating = value;
                }
            }
            public Movie(string title, string genre, int rating)
            {
                Title = title;
                Genre = genre;
                Rating = rating; // يستخدم validation
            }
        }
        #endregion
        #region ClassUser 
        class User
        {
            public string Name { get; set; }
            public int WatchCount { get; private set; }

            public User(string name)
            {
                Name = name;
                WatchCount = 0;
            }

            public void WatchMovie(Movie movie)
            {
                WatchCount++;

                WatchSession session = new WatchSession(Name, movie.Title);

                Console.WriteLine($"{session.UserName} is watching {session.MovieTitle}");
            }

            public void RateMovie(Movie movie, int rate)
            {
                if (rate >= 1 && rate <= 10)
                {
                    movie.Rating = rate;
                    Console.WriteLine($"{Name} rated {movie.Title} = {rate}");
                }
                else
                {
                    Console.WriteLine("Invalid rating!");
                }
            }
        }

        #endregion
        #region WatchSession Class
        class WatchSession
        {
            public string UserName { get; set; }
            public string MovieTitle { get; set; }

            public WatchSession(string userName, string movieTitle)
            {
                UserName = userName;
                MovieTitle = movieTitle;
            }
        }
        #endregion
        static void Main(string[] args)
        {
            Movie m1 = new Movie("Inception", "Sci-Fi", 9);
            User u1 = new User("Ali");

            u1.WatchMovie(m1);
            u1.RateMovie(m1, 10);

        }
    }
}
