import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { ExceptionsRow } from "./ExceptionsRow";

export interface ExceptionsColumns {
    Id: Column<ExceptionsRow>;
    Guid: Column<ExceptionsRow>;
    ApplicationName: Column<ExceptionsRow>;
    MachineName: Column<ExceptionsRow>;
    CreationDate: Column<ExceptionsRow>;
    Type: Column<ExceptionsRow>;
    IsProtected: Column<ExceptionsRow>;
    Host: Column<ExceptionsRow>;
    Url: Column<ExceptionsRow>;
    HttpMethod: Column<ExceptionsRow>;
    IpAddress: Column<ExceptionsRow>;
    Source: Column<ExceptionsRow>;
    Message: Column<ExceptionsRow>;
    Detail: Column<ExceptionsRow>;
    StatusCode: Column<ExceptionsRow>;
    Sql: Column<ExceptionsRow>;
    DeletionDate: Column<ExceptionsRow>;
    FullJson: Column<ExceptionsRow>;
    ErrorHash: Column<ExceptionsRow>;
    DuplicateCount: Column<ExceptionsRow>;
}

export class ExceptionsColumns extends ColumnsBase<ExceptionsRow> {
    static readonly columnsKey = 'Default.Exceptions';
    static readonly Fields = fieldsProxy<ExceptionsColumns>();
}