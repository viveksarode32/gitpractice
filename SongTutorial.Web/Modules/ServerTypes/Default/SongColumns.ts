import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { SongRow } from "./SongRow";

export interface SongColumns {
    Id: Column<SongRow>;
    Title: Column<SongRow>;
    Artist: Column<SongRow>;
    Album: Column<SongRow>;
    ReleaseDate: Column<SongRow>;
    Platform: Column<SongRow>;
    Duration: Column<SongRow>;
    YouTubeUrl: Column<SongRow>;
}

export class SongColumns extends ColumnsBase<SongRow> {
    static readonly columnsKey = 'Default.Song';
    static readonly Fields = fieldsProxy<SongColumns>();
}