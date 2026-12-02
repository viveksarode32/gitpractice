import { EntityGrid } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { SongColumns, SongRow, SongService } from "../../ServerTypes/Default";
import { SongDialog } from "./SongDialog";
import { YouTubePlayerDialog } from "./YouTubePlayerDialog";

export class SongGrid extends EntityGrid<SongRow> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Default.");

    protected override getColumnsKey() { return SongColumns.columnsKey; }
    protected override getDialogType() { return SongDialog; }
    protected override getRowDefinition() { return SongRow; }
    protected override getService() { return SongService.baseUrl; }

    protected override getColumns(): Column[] {
        const columns = super.getColumns();
        const playCol = columns.find(c => c.field === SongRow.Fields.YouTubeUrl);
        if (playCol) {
            playCol.cssClass = "d-flex align-items-center justify-content-center";
            playCol.format = ctx => {
                const url = ctx.value as string;
                if (!url) return "";
                return (
                    <a
                        class="btn btn-sm btn-primary play-song-btn d-inline-flex align-items-center justify-content-center"
                        href="javascript:;"
                        title="Play Song"
                        style="width: 28px; height: 24px; padding: 0;"
                    >
                        <i class="fa fa-play" style="font-size: 11px; margin-left: 1px;" />
                    </a>
                );
            };
        }
        return columns;
    }

    protected override onClick(e: Event, row: number, cell: number): void {
        super.onClick(e, row, cell);
        if (e.defaultPrevented) return;

        const target = e.target as HTMLElement;
        const playBtn = target?.closest?.(".play-song-btn");
        if (playBtn) {
            e.preventDefault();
            const item = this.itemAt(row);
            if (item?.YouTubeUrl) {
                new YouTubePlayerDialog({
                    videoUrl: item.YouTubeUrl,
                    songTitle: item.Title
                }).dialogOpen();
            }
        }
    }
}
