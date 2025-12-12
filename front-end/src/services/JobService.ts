import {IJob, IJobCreate, IJobMove, IJobUpdate} from "../models/IJobModels";
import {baseService} from "./BaseService";

export const jobAPI = baseService.injectEndpoints({
    endpoints: (build) => ({
        fetchAllJobs: build.query<IJob[], void>({
            query: () => ({
                url: `Job/GetAll`,
            }),
            providesTags: ['Job']
        }),
        createJob: build.mutation<IJob, IJobCreate>({
            query: (body) => ({
                url: `Job/Create`,
                method: 'POST',
                body: body
            }),
            invalidatesTags: ['Job', 'Column'],
        }),
        deleteJob: build.mutation<IJob, number>({
            query: (id) => ({
                url: `Job/Delete/${id}`,
                method: 'DELETE',
            }),
            invalidatesTags: ['Job', 'Column'],
        }),
        updateJob: build.mutation<IJob, IJobUpdate>({
            query: (body) => ({
                url: `Job/Update`,
                method: 'PUT',
                body: body
            }),
            invalidatesTags: ['Job', 'Column'],
        }),
        moveJob: build.mutation<IJob, IJobMove>({
            query: (body) => ({
                url: `Job/Move`,
                method: 'POST',
                body: body
            }),
            invalidatesTags: ['Job', 'Column'],
        }),
    })
})