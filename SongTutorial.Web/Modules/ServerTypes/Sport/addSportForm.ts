import { initFormType, IntegerEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface addSportForm {
    Name: StringEditor;
    Type: StringEditor;
    NumberOfPlayers: IntegerEditor;
}

export class addSportForm extends PrefixedContext {
    static readonly formKey = 'Sport.addSport';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!addSportForm.init) {
            addSportForm.init = true;

            initFormType(addSportForm, [
                'Name', StringEditor,
                'Type', StringEditor,
                'NumberOfPlayers', IntegerEditor
            ]);
        }
    }
}