using Serenity.Navigation;
using MyPages = SongTutorial.Default.Pages;

[assembly: NavigationMenu(1000, "Default", icon: "fa-home")]
[assembly: NavigationLink(int.MaxValue, "Default/Exceptions", typeof(MyPages.ExceptionsPage), icon: "fa-exclamation-triangle")]
[assembly: NavigationLink(int.MaxValue, "Default/Song", typeof(MyPages.SongPage), icon: "fa-music")]