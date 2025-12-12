import React, { FC, useState } from 'react';
import { Card, Button, Tag, Space, Typography } from 'antd';
import { IJob, IJobMove } from '../../../models/IJobModels';
import { SettingOutlined, CalendarOutlined } from '@ant-design/icons';
import { FormMode, JobForm } from '../Form/JobForm';
import { ILabel } from '../../../models/ILabelModels';
import { IColumn } from '../../../models/IColumnModels';
import { jobAPI } from '../../../services/JobService';
import { jobToMoveSlice } from "../../../store/reducers/JobToMoveSlice";
import { useAppDispatch, useAppSelector } from "../../../hooks/redux";
import classNames from 'classnames';
import './JobItem.scss';

const { Text } = Typography;

interface JobItemProps {
    job: IJob;
    column: IColumn;
    setIsDragOverColumn: (isDragOver: boolean) => void;
}

export const JobItem: FC<JobItemProps> = ({ job, column, setIsDragOverColumn }) => {
    const [isEditJobModalOpen, setIsEditJobModalOpen] = useState(false);
    const [isDragging, setIsDragging] = useState(false);
    const [isDragOver, setIsDragOver] = useState(false);
    const [dragPosition, setDragPosition] = useState<'top' | 'bottom' | null>(null);

    const [moveJob, { isLoading: isMoving }] = jobAPI.useMoveJobMutation();

    const { addJobToMove, removeJobToMove } = jobToMoveSlice.actions;
    const { jobToMove } = useAppSelector(state => state.jobToMoveReducer);
    const dispatch = useAppDispatch();

    const dragStartHandler = (e: React.DragEvent<HTMLDivElement>) => {
        setIsDragging(true);

        const dragData: IJobMove = {
            jobId: job.id,
            targetColumnId: column.id,
            targetPosition: job.position,
        };
        dispatch(addJobToMove(dragData));

        e.currentTarget.style.opacity = '0.4';
    };

    const dragEndHandler = (e: React.DragEvent<HTMLDivElement>) => {
        setIsDragging(false);
        setDragPosition(null);

        console.log('Draged Job for Remove:', jobToMove);
        dispatch(removeJobToMove());
        console.log('Remove Job is:', jobToMove);

        e.currentTarget.style.opacity = '1';
        e.currentTarget.style.boxShadow = '';
        e.currentTarget.style.borderTop = '';
        e.currentTarget.style.borderBottom = '';
    };

    const isTopHalf = (e: React.DragEvent<HTMLDivElement>) => {
        const rect = e.currentTarget.getBoundingClientRect();
        const midpoint = rect.top + rect.height / 2;
        return e.clientY < midpoint;
    }

    const dragOverHandler = (e: React.DragEvent<HTMLDivElement>) => {
        e.preventDefault();
        e.stopPropagation();

        setIsDragOver(true);
        setIsDragOverColumn(false);

        const isTop = isTopHalf(e);
        setDragPosition(isTop ? 'top' : 'bottom');
    };

    const dragLeaveHandler = (e: React.DragEvent<HTMLDivElement>) => {
        e.stopPropagation();
        setIsDragOver(false);
        setDragPosition(null);
    };

    const dropHandler = async (e: React.DragEvent<HTMLDivElement>) => {
        e.preventDefault();
        e.stopPropagation();

        setIsDragOver(false);
        setDragPosition(null);

        try {
            if (!jobToMove) {
                console.error('No drag data found');
                return;
            }

            if (jobToMove.jobId === job.id) {
                console.log('Dropped on itself, ignoring');
                return;
            }

            const isTop = isTopHalf(e);

            let targetPosition: number;

            if (jobToMove.targetColumnId === column.id) {
                if (jobToMove.targetPosition < job.position) {
                    targetPosition = isTop ? job.position - 1 : job.position;
                } else {
                    targetPosition = isTop ? job.position : job.position + 1;
                }
            } else {
                targetPosition = isTop ? job.position : job.position + 1;
            }

            await moveJob({
                jobId: jobToMove.jobId,
                targetColumnId: column.id,
                targetPosition: targetPosition,
            }).unwrap();

        } catch (error: any) {
            console.error('Failed to move job:', error);
        }
    };

    const formatDate = (date?: Date) => {
        if (!date) return '';
        return new Date(date).toLocaleDateString();
    };

    const jobItemClasses = classNames(
        'job-item',
        {
            'job-item--dragging': isDragging,
            'job-item--moving': isMoving,
            'job-item--drag-over': isDragOver,
            'job-item--drag-over-top': isDragOver && dragPosition === 'top',
            'job-item--drag-over-bottom': isDragOver && dragPosition === 'bottom'
        }
    );

    return (
        <div
            draggable={!isMoving}
            onDragOver={dragOverHandler}
            onDragLeave={dragLeaveHandler}
            onDragStart={dragStartHandler}
            onDragEnd={dragEndHandler}
            onDrop={dropHandler}
            className={jobItemClasses}
        >
            <Card
                className="job-card"
                size="small"
                hoverable={!isDragging}
            >
                {/* Заголовок та кнопка налаштувань */}
                <div className="job-header">
                    <Text strong className="job-title">
                        {job.title}
                    </Text>

                    <Button
                        type="text"
                        icon={<SettingOutlined />}
                        size="small"
                        style={{ marginLeft: 8 }}
                        onClick={() => setIsEditJobModalOpen(true)}
                        disabled={isDragging || isMoving}
                    />
                </div>

                {/* Опис job'у */}
                {job.description && (
                    <Text className="job-description">
                        {job.description}
                    </Text>
                )}

                {/* Контейнер для мета-даних (dueDate та labels) */}
                <div className="job-meta">
                    {/* Дедлайн */}
                    {job.dueDate && (
                        <Space size="small">
                            <CalendarOutlined style={{ color: '#8c8c8c', fontSize: '12px' }} />
                            <Text type="secondary" className="job-deadline">
                                Deadline: {formatDate(job.dueDate)}
                            </Text>
                        </Space>
                    )}

                    {/* Лейбли */}
                    {job.labels && job.labels.length > 0 && (
                        <div className="job-labels">
                            {job.labels.map((label: ILabel) => (
                                <Tag
                                    key={label.id}
                                    color={label.color || '#1890ff'}
                                    className="job-label"
                                >
                                    {label.name}
                                </Tag>
                            ))}
                        </div>
                    )}
                </div>

                {/* Індикатор переміщення */}
                {isMoving && (
                    <div className="job-moving-overlay">
                        <Text type="secondary">Переміщення...</Text>
                    </div>
                )}
            </Card>

            {/* Модальне вікно редагування job'у */}
            <JobForm
                isModalOpen={isEditJobModalOpen}
                setIsModalOpen={setIsEditJobModalOpen}
                mode={FormMode.UPDATE}
                initialData={job}
            />
        </div>
    );
};