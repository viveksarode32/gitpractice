import { EntityDialog } from "@serenity-is/corelib";
import { MovieForm, MovieRow, MovieService } from "../../ServerTypes/Movie";

export class MovieDialog extends EntityDialog<MovieRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("SongTutorial.Movie.");

    protected override getFormKey() { return MovieForm.formKey; }
    protected override getRowDefinition() { return MovieRow; }
    protected override getService() { return MovieService.baseUrl; }

    protected form = new MovieForm(this);
}