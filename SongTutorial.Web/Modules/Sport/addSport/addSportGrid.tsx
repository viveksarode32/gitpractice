import { EntityGrid } from "@serenity-is/corelib";
import { addSportColumns, addSportRow, addSportService } from "../../ServerTypes/Sport";
import { addSportDialog } from "./addSportDialog";

export class addSportGrid extends EntityGrid<addSportRow> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Sport.");

    protected override getColumnsKey() { return addSportColumns.columnsKey; }
    protected override getDialogType() { return addSportDialog; }
    protected override getRowDefinition() { return addSportRow; }
    protected override getService() { return addSportService.baseUrl; }
}