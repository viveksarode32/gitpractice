import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { MovieRow } from "./MovieRow";

export interface MovieColumns {
    Id: Column<MovieRow>;
    Title: Column<MovieRow>;
    Director: Column<MovieRow>;
    Genre: Column<MovieRow>;
    ReleaseDate: Column<MovieRow>;
    Runtime: Column<MovieRow>;
}

export class MovieColumns extends ColumnsBase<MovieRow> {
    static readonly columnsKey = 'Movie.Movie';
    static readonly Fields = fieldsProxy<MovieColumns>();
}