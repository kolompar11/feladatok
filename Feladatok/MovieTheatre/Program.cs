using MovieTheatre;
using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static void Main(string[] args)
    {
        Movie action1 = new Movie("Action 1", 110, 2026);
        Movie action2 = new Movie("Action 2", 139, 2026);
        Movie comedy1 = new Movie("Comedy 1", 123, 2025);
        Movie comedy2 = new Movie("Comedy 2", 98, 1994);
        Movie historical1 = new Movie("Historical 1", 76, 2000);
        Cinema puskas = new Cinema("Puskas", 4);
        puskas.Movies.Add(action1);
        puskas.Movies.Add(action2);
        puskas.Movies.Add(comedy1);
        puskas.Movies.Add(comedy2);
        puskas.Movies.Add(historical1);
        Console.WriteLine(puskas.Movies.Count);
        Console.WriteLine(puskas.Movies.Contains(action1));
        Console.WriteLine(puskas.Movies[2].Title);
        Movie extra = new Movie("Extra Film", 105, 2024);
        puskas.Movies.Add(extra);
        puskas.Movies.Insert(2, extra);
        Console.WriteLine(puskas.Movies[2].Title);
        Console.WriteLine(puskas.Movies[3].Title);
        Movie longestMovie = puskas.Movies
            .OrderByDescending(m => m.Length)
            .First();
        Console.WriteLine(longestMovie.Length);
        Console.WriteLine(puskas.Movies.IndexOf(longestMovie));
        Console.WriteLine(longestMovie.Title);
        Console.WriteLine(puskas.Movies.Average(m => m.Length));
        puskas.Screenings[1] = action1;
        puskas.Screenings[2] = action2;
        puskas.Screenings[3] = comedy1;
        puskas.Screenings[4] = comedy2;
        Console.WriteLine(puskas.Screenings.Count);
        foreach (var key in puskas.Screenings.Keys)
        {
            Console.WriteLine(key);
        }
        foreach (var value in puskas.Screenings.Values)
        {
            Console.WriteLine(value.Title);
        }
        Console.WriteLine(puskas.Screenings.ContainsKey(2));
        if (puskas.Screenings.ContainsKey(2))
        {
            Console.WriteLine(puskas.Screenings[2].Title);
        }
        foreach (var movie in puskas.Screenings.Values)
        {
            Console.WriteLine(movie.Title);
        }
        if (!puskas.Screenings.ContainsKey(6))
        {
            Movie extraMovie = new Movie("Extra Movie", 120, 2025);
            puskas.Screenings.Add(6, extraMovie);
        }
        Movie longestScreening = puskas.Screenings.Values
            .OrderByDescending(m => m.Length)
            .First();
        Console.WriteLine(longestScreening.Title);
        Console.WriteLine(longestScreening.Length);
        Console.WriteLine(
            puskas.Screenings.Values.Average(m => m.Length)
        );
        puskas.InitEmptyCinema();
        puskas.AddMovieToScreen(1, action1);
        puskas.AddMovieToScreen(1, action2);
        puskas.AddMovieToScreen(2, comedy1);
        puskas.AddMovieToScreen(2, comedy2);
        puskas.AddMovieToScreen(3, historical1);
        puskas.AddMovieToScreen(4, extra);
        foreach (var room in puskas.ScreeningsAll)
        {
            Console.WriteLine("Terem: " + room.Key);
            foreach (var movie in room.Value)
            {
                Console.WriteLine(movie.Title);
            }
        }
    }
}