import {ILabel, ILabelCreate} from "../models/ILabelModels";
import {baseService} from "./BaseService";

export const labelAPI = baseService.injectEndpoints({
    endpoints: (build) => ({
        fetchAllLabels: build.query<ILabel[], void>({
            query: () => ({
                url: `Label/GetAll`,
            }),
            providesTags: ['Label', 'Column']
        }),
        createLabel: build.mutation<ILabel, ILabelCreate>({
            query: (body) => ({
                url: `Label/Create`,
                method: 'POST',
                body: body
            }),
            invalidatesTags: ['Label', 'Column']
        }),
        deleteLabel: build.mutation<ILabel, number>({
            query: (id) => ({
                url: `Label/Delete/${id}`,
                method: 'DELETE',
            }),
            invalidatesTags: ['Label', 'Column']
        })
    })
})