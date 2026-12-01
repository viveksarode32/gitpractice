import { EntityDialog } from "@serenity-is/corelib";
import { ExceptionsForm, ExceptionsRow, ExceptionsService } from "../../ServerTypes/Default";

export class ExceptionsDialog extends EntityDialog<ExceptionsRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Default.");

    protected override getFormKey() { return ExceptionsForm.formKey; }
    protected override getRowDefinition() { return ExceptionsRow; }
    protected override getService() { return ExceptionsService.baseUrl; }

    protected form = new ExceptionsForm(this);
}