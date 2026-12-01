import { fieldsProxy } from "@serenity-is/corelib";

export interface SongRow {
    Id?: number;
    Title?: string;
    Artist?: string;
    Album?: string;
    ReleaseDate?: string;
    Platform?: string;
}

export abstract class SongRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'Title';
    static readonly localTextPrefix = 'Default.Song';
    static readonly deletePermission = 'Administration:General';
    static readonly insertPermission = 'Administration:General';
    static readonly readPermission = 'Administration:General';
    static readonly updatePermission = 'Administration:General';

    static readonly Fields = fieldsProxy<SongRow>();
}