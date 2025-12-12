import {combineReducers, configureStore} from "@reduxjs/toolkit";
import jobToMoveReducer from './reducers/JobToMoveSlice'
import {baseService} from "../services/BaseService";

const rootReducer = combineReducers({
    jobToMoveReducer,
    [baseService.reducerPath]: baseService.reducer,
})

export const setupStore = () => {
    return configureStore({
        reducer: rootReducer,
        middleware: (getDefaultMiddleware) =>
            getDefaultMiddleware()
                .concat(baseService.middleware)
    })
}

export type RootState = ReturnType<typeof rootReducer>
export type AppStore = ReturnType<typeof setupStore>
export type AppDispatch = AppStore['dispatch']