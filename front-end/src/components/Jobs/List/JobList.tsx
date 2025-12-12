import React, { FC, useMemo } from 'react';
import { IColumn } from '../../../models/IColumnModels';
import { JobItem } from '../Item/JobItem';
import './JobList.scss';

interface JobListProps {
    column: IColumn;
    setIsDragOverColumn: (isDragOver: boolean) => void;
}

export const JobList: FC<JobListProps> = ({ column, setIsDragOverColumn }) => {

    const sortedJobs = useMemo(() => {
        return [...(column.jobs || [])].sort((a, b) => a.position - b.position);
    }, [column.jobs]);

    if (!sortedJobs.length) {
        return (
            <div className="job-list-empty-state">
                <div className="job-list-empty-icon">📋</div>
            </div>
        );
    }

    return (
        <div className="job-list-container" data-column-id={column.id}>
            {sortedJobs.map((job) => (
                <JobItem
                    key={job.id}
                    job={job}
                    column={column}
                    setIsDragOverColumn={setIsDragOverColumn}
                />
            ))}
        </div>
    );
};