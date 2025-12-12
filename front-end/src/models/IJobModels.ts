import {ILabel} from "./ILabelModels";

export interface IJob {
    id: number;
    title: string;
    description?: string;
    position: number;
    dueDate?: Date;
    createdAt: Date;
    updatedAt?: Date;
    columnId: number;
    labels?: ILabel[];
}

export interface IJobCreate {
    title: string;
    description?: string;
    dueDate?: Date;
    columnId: number;
    labelIds?: number[];
}

export interface IJobUpdate {
    id: number;
    title: string;
    description?: string;
    position: number;
    dueDate?: Date;
    columnId: number;
    labelIds?: number[];
}

export interface IJobMove {
    jobId: number;
    targetColumnId: number;
    targetPosition: number;
}