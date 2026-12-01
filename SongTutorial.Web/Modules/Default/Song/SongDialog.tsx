import { EntityDialog } from "@serenity-is/corelib";
import { SongForm, SongRow, SongService } from "../../ServerTypes/Default";

export class SongDialog extends EntityDialog<SongRow, any> {

    static override [Symbol.typeInfo] =
        this.registerClass("SongTutorial.Default.");

    protected override getFormKey() { return SongForm.formKey; }
    protected override getRowDefinition() { return SongRow; }
    protected override getService() { return SongService.baseUrl; }

    protected form = new SongForm(this);

    // New code
    protected override updateInterface(): void {

        super.updateInterface();

        if (this.isEditMode()) {
            this.form.Title.readOnly = true;
        }
    }
}