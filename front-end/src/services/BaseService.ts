import {createApi, fetchBaseQuery} from "@reduxjs/toolkit/query/react";

export const baseService = createApi({
    reducerPath: 'api',
    baseQuery: fetchBaseQuery({ baseUrl: 'http://localhost:5202/api/' }),
    tagTypes: ['Job', 'Column', 'Label'],
    endpoints: () => ({}),
});