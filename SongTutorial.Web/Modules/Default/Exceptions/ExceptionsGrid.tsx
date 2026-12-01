import { EntityGrid } from "@serenity-is/corelib";
import { ExceptionsColumns, ExceptionsRow, ExceptionsService } from "../../ServerTypes/Default";
import { ExceptionsDialog } from "./ExceptionsDialog";

export class ExceptionsGrid extends EntityGrid<ExceptionsRow> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Default.");

    protected override getColumnsKey() { return ExceptionsColumns.columnsKey; }
    protected override getDialogType() { return ExceptionsDialog; }
    protected override getRowDefinition() { return ExceptionsRow; }
    protected override getService() { return ExceptionsService.baseUrl; }
}