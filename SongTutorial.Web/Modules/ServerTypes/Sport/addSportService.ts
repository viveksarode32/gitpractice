import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { addSportRow } from "./addSportRow";

export namespace addSportService {
    export const baseUrl = 'Sport/addSport';

    export declare function Create(request: SaveRequest<addSportRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<addSportRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<addSportRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<addSportRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<addSportRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<addSportRow>>;

    export const Methods = {
        Create: "Sport/addSport/Create",
        Update: "Sport/addSport/Update",
        Delete: "Sport/addSport/Delete",
        Retrieve: "Sport/addSport/Retrieve",
        List: "Sport/addSport/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>addSportService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}