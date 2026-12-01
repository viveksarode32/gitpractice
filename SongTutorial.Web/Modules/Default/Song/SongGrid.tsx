import { EntityGrid } from "@serenity-is/corelib";
import { SongColumns, SongRow, SongService } from "../../ServerTypes/Default";
import { SongDialog } from "./SongDialog";

export class SongGrid extends EntityGrid<SongRow> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Default.");

    protected override getColumnsKey() { return SongColumns.columnsKey; }
    protected override getDialogType() { return SongDialog; }
    protected override getRowDefinition() { return SongRow; }
    protected override getService() { return SongService.baseUrl; }
}