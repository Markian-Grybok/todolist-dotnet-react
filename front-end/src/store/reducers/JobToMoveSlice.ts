import {createSlice, PayloadAction} from "@reduxjs/toolkit";
import {IJobMove} from "../../models/IJobModels";

interface JobToMoveState {
    jobToMove: IJobMove | null;
    isLoading: boolean;
    error: string;
}

const initialState: JobToMoveState = {
    jobToMove: null,
    isLoading: false,
    error: '',
}

export const jobToMoveSlice = createSlice({
    name: 'jobToMove',
    initialState,
    reducers: {
        addJobToMove(state, action: PayloadAction<IJobMove>){
            state.jobToMove = action.payload;
        },
        removeJobToMove(state) {
            state.jobToMove = null;
        }
    }
})

export default jobToMoveSlice.reducer;