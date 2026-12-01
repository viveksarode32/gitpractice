using Serenity.Navigation;
using MyPages = SongTutorial.Movie.Pages;

[assembly: NavigationMenu(2000, "Movie", icon: "fa-film")]
[assembly: NavigationLink(int.MaxValue, "Movie/Movie", typeof(MyPages.MoviePage), icon: "fa-video-camera")]