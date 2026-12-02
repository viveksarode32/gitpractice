import { DateEditor, initFormType, IntegerEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface SongForm {
    Title: StringEditor;
    Artist: StringEditor;
    Album: StringEditor;
    ReleaseDate: DateEditor;
    Platform: StringEditor;
    Duration: IntegerEditor;
    YouTubeUrl: StringEditor;
}

export class SongForm extends PrefixedContext {
    static readonly formKey = 'Default.Song';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!SongForm.init) {
            SongForm.init = true;

            initFormType(SongForm, [
                'Title', StringEditor,
                'Artist', StringEditor,
                'Album', StringEditor,
                'ReleaseDate', DateEditor,
                'Platform', StringEditor,
                'Duration', IntegerEditor,
                'YouTubeUrl', StringEditor
            ]);
        }
    }
}