import {IColumnCreate, IColumn, IColumnUpdate} from "../models/IColumnModels";
import {baseService} from "./BaseService";

export const columnAPI = baseService.injectEndpoints({
    endpoints: (build) => ({
        fetchAllColumns: build.query<IColumn[], void>({
            query: () => ({
                url: `Column/GetAll`,
            }),
            providesTags: ['Column']
        }),
        createColumn: build.mutation<IColumn, IColumnCreate>({
            query: (body) => ({
                url: `Column/Create`,
                method: 'POST',
                body: body
            }),
            invalidatesTags: ['Column']
        }),
        deleteColumn: build.mutation<IColumn, number>({
            query: (id) => ({
                url: `Column/Delete/${id}`,
                method: 'DELETE',
            }),
            invalidatesTags: ['Column']
        }),
        updateColumn: build.mutation<IColumn, IColumnUpdate>({
            query: (body) => ({
                url: `Column/Update`,
                method: 'PUT',
                body: body
            }),
            invalidatesTags: ['Column']
        }),
    })
})