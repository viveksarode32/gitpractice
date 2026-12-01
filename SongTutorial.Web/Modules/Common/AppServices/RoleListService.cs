using MyRow = SongTutorial.Administration.RoleRow;

namespace SongTutorial.AppServices;

/// <summary>
/// Lists the roles, e.g. for the editors that pick roles.
/// </summary>
public class RoleListService(ISqlConnections sqlConnections) : BaseRoleListService<MyRow>(sqlConnections)
{
}
