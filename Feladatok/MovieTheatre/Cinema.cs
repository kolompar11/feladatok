using MovieTheatre;
using System;
using System.Collections.Generic;
public class Cinema
{
    public string Name { get; private set; }
    public int NrOfRooms { get; private set; }
    public List<Movie> Movies { get; set; }
    public Dictionary<int, Movie> Screenings { get; set; }
    public Dictionary<int, List<Movie>> ScreeningsAll { get; set; }
    public Cinema(string name, int nrOfRooms, List<Movie> movies)
    {
        Name = name;
        if (nrOfRooms < 0)
        NrOfRooms = nrOfRooms;
        Movies = movies;
        Screenings = new Dictionary<int, Movie>();
        ScreeningsAll = new Dictionary<int, List<Movie>>();
    }
    public Cinema(string name, int nrOfRooms)
    {
        Name = name;
        if (nrOfRooms < 0)
        NrOfRooms = nrOfRooms;
        Movies = new List<Movie>();
        Screenings = new Dictionary<int, Movie>();
        ScreeningsAll = new Dictionary<int, List<Movie>>();
    }
    public void AddMovie(Movie movie)
    {
        Movies.Add(movie);
    }
    public void InitEmptyCinema()
    {
        ScreeningsAll = new Dictionary<int, List<Movie>>();
        for (int i = 1; i <= NrOfRooms; i++)
        {
            ScreeningsAll.Add(i, new List<Movie>());
        }
    }
    public void AddMovieToScreen(int screen, Movie movie)
    {
        if (!ScreeningsAll.ContainsKey(screen))
        {
            Console.WriteLine("Az adott terem nem létezik");
        }
        else
        {
            ScreeningsAll[screen].Add(movie);
        }
    }
}