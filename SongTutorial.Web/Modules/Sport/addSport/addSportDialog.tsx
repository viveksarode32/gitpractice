import { EntityDialog } from "@serenity-is/corelib";
import { addSportForm, addSportRow, addSportService } from "../../ServerTypes/Sport";

export class addSportDialog extends EntityDialog<addSportRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Sport.");

    protected override getFormKey() { return addSportForm.formKey; }
    protected override getRowDefinition() { return addSportRow; }
    protected override getService() { return addSportService.baseUrl; }

    protected form = new addSportForm(this);
}