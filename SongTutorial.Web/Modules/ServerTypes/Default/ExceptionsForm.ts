import { BooleanEditor, DateEditor, initFormType, IntegerEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface ExceptionsForm {
    Guid: StringEditor;
    ApplicationName: StringEditor;
    MachineName: StringEditor;
    CreationDate: DateEditor;
    Type: StringEditor;
    IsProtected: BooleanEditor;
    Host: StringEditor;
    Url: StringEditor;
    HttpMethod: StringEditor;
    IpAddress: StringEditor;
    Source: StringEditor;
    Message: StringEditor;
    Detail: StringEditor;
    StatusCode: IntegerEditor;
    Sql: StringEditor;
    DeletionDate: DateEditor;
    FullJson: StringEditor;
    ErrorHash: IntegerEditor;
    DuplicateCount: IntegerEditor;
}

export class ExceptionsForm extends PrefixedContext {
    static readonly formKey = 'Default.Exceptions';
    declare private static init: boolean;

    constructor(...args: ConstructorParameters<typeof PrefixedContext>) {
        super(...args);

        if (!ExceptionsForm.init) {
            ExceptionsForm.init = true;

            initFormType(ExceptionsForm, [
                'Guid', StringEditor,
                'ApplicationName', StringEditor,
                'MachineName', StringEditor,
                'CreationDate', DateEditor,
                'Type', StringEditor,
                'IsProtected', BooleanEditor,
                'Host', StringEditor,
                'Url', StringEditor,
                'HttpMethod', StringEditor,
                'IpAddress', StringEditor,
                'Source', StringEditor,
                'Message', StringEditor,
                'Detail', StringEditor,
                'StatusCode', IntegerEditor,
                'Sql', StringEditor,
                'DeletionDate', DateEditor,
                'FullJson', StringEditor,
                'ErrorHash', IntegerEditor,
                'DuplicateCount', IntegerEditor
            ]);
        }
    }
}