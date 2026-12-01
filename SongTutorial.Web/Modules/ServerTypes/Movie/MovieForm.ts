import { DateEditor, initFormType, IntegerEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface MovieForm {
    Title: StringEditor;
    Director: StringEditor;
    Genre: StringEditor;
    ReleaseDate: DateEditor;
    Runtime: IntegerEditor;
}

export class MovieForm extends PrefixedContext {
    static readonly formKey = 'Movie.Movie';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!MovieForm.init) {
            MovieForm.init = true;

            initFormType(MovieForm, [
                'Title', StringEditor,
                'Director', StringEditor,
                'Genre', StringEditor,
                'ReleaseDate', DateEditor,
                'Runtime', IntegerEditor
            ]);
        }
    }
}