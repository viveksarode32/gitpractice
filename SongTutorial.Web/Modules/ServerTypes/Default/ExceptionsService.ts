import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { ExceptionsRow } from "./ExceptionsRow";

export namespace ExceptionsService {
    export const baseUrl = 'Default/Exceptions';

    export declare function Create(request: SaveRequest<ExceptionsRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<ExceptionsRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<ExceptionsRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<ExceptionsRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<ExceptionsRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<ExceptionsRow>>;

    export const Methods = {
        Create: "Default/Exceptions/Create",
        Update: "Default/Exceptions/Update",
        Delete: "Default/Exceptions/Delete",
        Retrieve: "Default/Exceptions/Retrieve",
        List: "Default/Exceptions/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>ExceptionsService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}