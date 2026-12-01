import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, ServiceRequest, serviceRequest } from "@serenity-is/corelib";
import { SongRow } from "./SongRow";

export namespace SongService {
    export const baseUrl = 'Default/Song';

    export declare function Create(request: SaveRequest<SongRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<SongRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<SongRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<SongRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<SongRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<SongRow>>;
    export declare function Hello(request: ServiceRequest, onSuccess?: (response: string) => void, opt?: ServiceOptions<any>): PromiseLike<string>;
    export declare function GetSongsByArtist(request: string, onSuccess?: (response: SongRow[]) => void, opt?: ServiceOptions<any>): PromiseLike<SongRow[]>;

    export const Methods = {
        Create: "Default/Song/Create",
        Update: "Default/Song/Update",
        Delete: "Default/Song/Delete",
        Retrieve: "Default/Song/Retrieve",
        List: "Default/Song/List",
        Hello: "Default/Song/Hello",
        GetSongsByArtist: "Default/Song/GetSongsByArtist"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List',
        'Hello',
        'GetSongsByArtist'
    ].forEach(x => {
        (<any>SongService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}