import React, { FC, useState } from 'react';
import { ColumnForm, FormMode } from '../Form/ColumnForm';
import { IColumn } from '../../../models/IColumnModels';
import { JobList } from '../../Jobs/List/JobList';
import { JobForm } from '../../Jobs/Form/JobForm';
import { Card, Dropdown, Button, Typography, message } from 'antd';
import {
    MoreOutlined,
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
} from '@ant-design/icons';
import { jobAPI } from '../../../services/JobService';
import { useAppSelector } from "../../../hooks/redux";
import './ColumnItem.scss';

const { Text } = Typography;

interface ColumnItemProps {
    column: IColumn;
    deleteColumn: (column: IColumn) => void;
}

export const ColumnItem: FC<ColumnItemProps> = ({ deleteColumn, column }) => {
    const menuItems = [
        {
            key: 'edit',
            icon: <EditOutlined />,
            label: 'Edit',
            onClick: () => setIsModalOpen(true),
        },
        {
            key: 'delete',
            icon: <DeleteOutlined />,
            label: 'Delete',
            danger: true,
            onClick: () => deleteColumn(column),
        },
    ];

    const [isModalOpen, setIsModalOpen] = useState<boolean>(false);
    const [isCreateJobModalOpen, setIsCreateJobModalOpen] = useState(false);
    const [isDragOver, setIsDragOver] = useState(false);

    const [moveJob] = jobAPI.useMoveJobMutation();

    const { jobToMove } = useAppSelector(state => state.jobToMoveReducer);

    const columnDropHandler = async (e: React.DragEvent<HTMLDivElement>) => {
        e.preventDefault();
        e.stopPropagation();

        setIsDragOver(false);

        try {
            if (!jobToMove) {
                console.error('No drag data found');
                return;
            }

            if (jobToMove.targetColumnId === column.id) {
                console.log('Dropped on itself, ignoring');
                return;
            }

            const maxPosition = column.jobs && column.jobs.length > 0
                ? Math.max(...column.jobs.map((j: any) => j.position))
                : -1;

            await moveJob({
                jobId: jobToMove.jobId,
                targetColumnId: column.id,
                targetPosition: maxPosition + 1,
            }).unwrap();

            message.success('Job переміщено в кінець колонки');
        } catch (e) {
            console.error('Failed to move job:', e);
        }
    };

    const columnDragOverHandler = (e: React.DragEvent<HTMLDivElement>) => {
        e.preventDefault();
        e.stopPropagation();
        setIsDragOver(true);
    };

    const columnDragLeaveHandler = (e: React.DragEvent<HTMLDivElement>) => {
        if (!e.currentTarget.contains(e.relatedTarget as Node)) {
            setIsDragOver(false);
        }
    };

    return (
        <div>
            <Card
                title={
                    <Text strong ellipsis={{ tooltip: column.name }}>
                        {column.name}
                        <span className="column-item-count">
                            ({column.jobs?.length || 0})
                        </span>
                    </Text>
                }
                extra={
                    <Dropdown
                        menu={{ items: menuItems }}
                        placement="bottomRight"
                        trigger={['click']}
                        arrow
                    >
                        <Button type="text" icon={<MoreOutlined />} size="small" />
                    </Dropdown>
                }
                actions={[
                    <Button
                        type="text"
                        icon={<PlusOutlined />}
                        onClick={() => setIsCreateJobModalOpen(true)}
                        className="column-item-add-btn"
                    >
                        Add Job
                    </Button>,
                ]}
                style={{
                    width: 300,
                    borderRadius: 8,
                    border: isDragOver ? '2px dashed grey' : undefined,
                    transition: 'all 0.2s ease',
                }}
                onDrop={columnDropHandler}
                onDragOver={columnDragOverHandler}
                onDragLeave={columnDragLeaveHandler}
            >

                <JobList column={column} setIsDragOverColumn={setIsDragOver} />
            </Card>

            <ColumnForm
                mode={FormMode.UPDATE}
                isModalOpen={isModalOpen}
                setIsModalOpen={setIsModalOpen}
                initialData={column}
            />

            <JobForm
                isModalOpen={isCreateJobModalOpen}
                setIsModalOpen={setIsCreateJobModalOpen}
                mode={FormMode.CREATE}
                columnId={column.id}
            />
        </div>
    );
};