export interface ILabel {
    id: number;
    name: string;
    color?: string;
    createdAt: Date;
}

export interface ILabelCreate {
    name: string;
    color?: string;
}