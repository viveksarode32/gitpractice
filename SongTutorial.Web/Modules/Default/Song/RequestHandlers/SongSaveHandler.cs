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
    // Duplicate and Duration validation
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

        if (Row.Duration.HasValue && Row.Duration.Value < 0)
        {
            throw new ValidationError(
                "Duration cannot be negative.");
        }
    }

    // Automatically assign default Platform
    protected override async Task BeforeSaveAsync(
        CancellationToken cancellationToken = default)
    {
        await base.BeforeSaveAsync(cancellationToken);

        if (IsCreate && string.IsNullOrWhiteSpace(Row.Platform))
        {
            Row.Platform = "Spotify";
        }
    }
}