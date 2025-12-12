import React, { FC, useState, useEffect } from 'react';
import { Button, DatePicker, Modal, Form, Input, Divider } from "antd";
import { IJob, IJobCreate, IJobUpdate } from "../../../models/IJobModels";
import { DeleteOutlined } from '@ant-design/icons';
import type { Dayjs } from 'dayjs';
import { jobAPI } from "../../../services/JobService";
import { LabelForm } from "../../Labels/Form/LabelForm";
import dayjs from 'dayjs';
import classNames from 'classnames';
import './JobForm.scss';

export enum FormMode {
    CREATE = 'create',
    UPDATE = 'update'
}

interface JobFormBaseProps {
    isModalOpen: boolean;
    setIsModalOpen: (isOpen: boolean) => void;
    mode: FormMode;
    initialData?: IJob | null;
}

interface JobFormCreateProps extends JobFormBaseProps {
    mode: FormMode.CREATE;
    columnId: number;
}

interface JobFormUpdateProps extends JobFormBaseProps {
    mode: FormMode.UPDATE;
    columnId?: never;
}

type JobFormProps = JobFormCreateProps | JobFormUpdateProps;

export const JobForm: FC<JobFormProps> = ({
                                              isModalOpen,
                                              setIsModalOpen,
                                              mode,
                                              columnId,
                                              initialData = null
                                          }) => {
    const [form] = Form.useForm();
    const [loading, setLoading] = useState(false);

    const [selectedLabels, setSelectedLabels] = useState<number[]>([]);
    const [deadline, setDeadline] = useState<Dayjs | null>(null);

    const [deleteJob] = jobAPI.useDeleteJobMutation()
    const [createJob] = jobAPI.useCreateJobMutation()
    const [updateJob] = jobAPI.useUpdateJobMutation()

    useEffect(() => {
        form.setFieldsValue({
            title: initialData?.title,
            description: initialData?.description
        });

        initialData?.dueDate && setDeadline(dayjs(initialData.dueDate));

        setSelectedLabels(initialData?.labels?.map(label => label.id) || []);
    }, [initialData, form, isModalOpen]);

    const handleSubmit = async () => {
        try {
            setLoading(true);
            const values = await form.getFieldsValue();

            if (mode === FormMode.CREATE) {
                const createData: IJobCreate = {
                    title: values.title,
                    description: values.description,
                    dueDate: deadline?.toDate(),
                    columnId: columnId,
                    labelIds: selectedLabels
                };
                await handleAddJob(createData);
            } else if (mode === FormMode.UPDATE && initialData) {
                const updateData: IJobUpdate = {
                    id: initialData.id,
                    title: values.title,
                    description: values.description,
                    position: initialData.position,
                    dueDate: deadline?.toDate(),
                    columnId: initialData.columnId,
                    labelIds: selectedLabels
                };
                await handleUpdateJob(updateData)
            }

            handleCancel();
        } catch (error) {
            console.error('Submit failed:', error);
        } finally {
            setLoading(false);
        }
    };

    const handleAddJob = async (newJob: IJobCreate) => {
        await createJob(newJob)
        setIsModalOpen(false);
    }

    const handleUpdateJob = async (updatedJob: IJobUpdate) => {
        console.log('updateJob');
        await updateJob(updatedJob)
        setIsModalOpen(false);
    }

    const handleDeleteJob = async () => {
        console.log('Deleting job:', initialData?.id);
        initialData?.id && await deleteJob(initialData.id)
        setIsModalOpen(false);
    };

    const handleCancel = () => {
        setIsModalOpen(false);
        form.resetFields();
        setDeadline(null);
        setSelectedLabels([]);
    };

    const handleDateChange = (date: Dayjs | null) => {
        setDeadline(date);
    };

    const getModalTitle = () => {
        return mode === FormMode.CREATE ? 'Create New Job' : 'Edit Job';
    };

    const getSubmitButtonText = () => {
        return mode === FormMode.CREATE ? 'Create' : 'Update';
    };

    const modalClasses = classNames(
        'job-form-modal'
    );

    const deleteButtonClasses = classNames(
        'job-form-delete-btn'
    );

    return (
        <Modal
            title={getModalTitle()}
            open={isModalOpen}
            onOk={handleSubmit}
            onCancel={handleCancel}
            confirmLoading={loading}
            okText={getSubmitButtonText()}
            cancelText="Cancel"
            width={650}
            className={modalClasses}
            footer={[
                mode === FormMode.UPDATE && (
                    <Button
                        key="delete"
                        danger
                        icon={<DeleteOutlined />}
                        onClick={handleDeleteJob}
                        className={deleteButtonClasses}
                    >
                        Delete Job
                    </Button>
                ),
                <Button key="cancel" onClick={handleCancel}>
                    Cancel
                </Button>,
                <Button key="submit" type="primary" onClick={handleSubmit}>
                    {getSubmitButtonText()}
                </Button>,
            ].filter(Boolean)}
        >
            <Form
                form={form}
                layout="vertical"
                name="jobForm"
            >
                <Form.Item
                    name="title"
                    label="Job Title"
                >
                    <Input
                        placeholder="Enter job title"
                        maxLength={100}
                        showCount
                        className="job-form-title-input"
                    />
                </Form.Item>

                <Form.Item
                    name="description"
                    label="Description"
                >
                    <Input.TextArea
                        placeholder="Enter job description"
                        rows={4}
                        maxLength={500}
                        showCount
                        className="job-form-description-textarea"
                    />
                </Form.Item>

                <Form.Item label="Deadline">
                    <DatePicker
                        value={deadline}
                        onChange={handleDateChange}
                        format="DD.MM.YYYY"
                        className="job-form-date-picker"
                        placeholder="Select deadline"
                    />
                </Form.Item>

                <Divider className="job-form-divider" />

                <LabelForm selectedLabels={selectedLabels} setSelectedLabels={setSelectedLabels} />
            </Form>
        </Modal>
    );
};