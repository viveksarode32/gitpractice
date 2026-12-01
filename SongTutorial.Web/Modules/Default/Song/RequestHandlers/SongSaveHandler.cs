using Serenity.Data;
using MyRow = SongTutorial.Default.SongRow;

namespace SongTutorial.Default;

public interface ISongSaveHandler :
    ISaveHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>
{ }

public class SongSaveHandler(IRequestContext context) :
    SaveRequestHandlerAsync<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ISongSaveHandler
{
    protected override async Task ValidateRequestAsync(
        CancellationToken cancellationToken = default)
    {
        await base.ValidateRequestAsync(cancellationToken);

        var fld = MyRow.Fields;

        var criteria = (fld.Title == Row.Title) &
                       (fld.Artist == Row.Artist);

        if (IsUpdate)
        {
            criteria = criteria & (fld.Id != Row.Id.Value);
        }

        if (Connection.Exists<MyRow>(criteria))
        {
            throw new ValidationError(
                "A song with this title and artist already exists.");
        }
    }
}