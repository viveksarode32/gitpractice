import { fieldsProxy } from "@serenity-is/corelib";

export interface addSportRow {
    Id?: number;
    Name?: string;
    Type?: string;
    NumberOfPlayers?: number;
}

export abstract class addSportRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'Name';
    static readonly localTextPrefix = 'Sport.addSport';
    static readonly deletePermission = 'Administration:General';
    static readonly insertPermission = 'Administration:General';
    static readonly readPermission = 'Administration:General';
    static readonly updatePermission = 'Administration:General';

    static readonly Fields = fieldsProxy<addSportRow>();
}