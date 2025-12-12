import {IJob} from "./IJobModels";

export interface IColumn {
    id: number;
    name: string;
    position: number;
    createdAt: Date;
    updatedAt?: Date;
    jobs?: IJob[];
}

export interface IColumnCreate {
    name: string;
}

export interface IColumnUpdate {
    id: number;
    name: string;
    position?: number;
}
