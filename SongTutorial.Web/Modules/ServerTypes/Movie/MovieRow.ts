import { fieldsProxy } from "@serenity-is/corelib";

export interface MovieRow {
    Id?: number;
    Title?: string;
    Director?: string;
    Genre?: string;
    ReleaseDate?: string;
    Runtime?: number;
}

export abstract class MovieRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'Title';
    static readonly localTextPrefix = 'Movie.Movie';
    static readonly deletePermission = 'Administration:General';
    static readonly insertPermission = 'Administration:General';
    static readonly readPermission = 'Administration:General';
    static readonly updatePermission = 'Administration:General';

    static readonly Fields = fieldsProxy<MovieRow>();
}