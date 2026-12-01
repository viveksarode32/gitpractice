using Serenity.Navigation;
using MyPages = SongTutorial.Sport.Pages;

[assembly: NavigationMenu(3000, "Sport", icon: "fa-futbol-o")]
[assembly: NavigationLink(int.MaxValue, "Sport/Add Sport", typeof(MyPages.addSportPage), icon: "fa-trophy")]