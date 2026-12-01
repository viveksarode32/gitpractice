import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { addSportRow } from "./addSportRow";

export interface addSportColumns {
    Id: Column<addSportRow>;
    Name: Column<addSportRow>;
    Type: Column<addSportRow>;
    NumberOfPlayers: Column<addSportRow>;
}

export class addSportColumns extends ColumnsBase<addSportRow> {
    static readonly columnsKey = 'Sport.addSport';
    static readonly Fields = fieldsProxy<addSportColumns>();
}