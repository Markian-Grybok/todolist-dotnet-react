import React, { FC, useEffect } from 'react';
import { Input, Modal, Form } from "antd";
import { IColumn, IColumnCreate, IColumnUpdate } from "../../../models/IColumnModels";
import { columnAPI } from "../../../services/ColumnService";
import './ColumnForm.scss';

export enum FormMode {
    CREATE = 'create',
    UPDATE = 'update'
}

interface ColumnFormProps {
    isModalOpen: boolean;
    setIsModalOpen: (isOpen: boolean) => void;
    mode: FormMode;
    initialData?: IColumn | null;
}

export const ColumnForm: FC<ColumnFormProps> = ({
                                                    isModalOpen,
                                                    setIsModalOpen,
                                                    mode,
                                                    initialData = null
                                                }) => {
    const [form] = Form.useForm();
    const [createColumn] = columnAPI.useCreateColumnMutation()
    const [updateColumn] = columnAPI.useUpdateColumnMutation();

    useEffect(() => {
        form.setFieldsValue({
            name: initialData?.name
        });
    }, [initialData, form, isModalOpen]);

    const handleSubmit = async () => {
        const values = await form.getFieldsValue();

        if (mode === FormMode.CREATE) {
            await handleAddColumn({ name: values.name });

        } else if (mode === FormMode.UPDATE && initialData) {
            const updateData: IColumnUpdate = {
                id: initialData.id,
                name: values.name,
                position: initialData.position
            };
            await handleUpdateColumn(updateData);
        }

        setIsModalOpen(false);
        form.resetFields();
    };

    const handleAddColumn = async (newColumn: IColumnCreate) => {
        try {
            await createColumn(newColumn).unwrap();
        } catch (e) {
            console.error(e);
        }
    };

    const handleUpdateColumn = async (updatedColumn: IColumnUpdate) => {
        try {
            await updateColumn(updatedColumn);
        } catch (e) {
            console.error(e);
        }
    };

    const handleCancel = () => {
        setIsModalOpen(false);
        form.resetFields();
    };

    const getModalTitle = () => {
        return mode === FormMode.CREATE ? 'Create New Column' : 'Edit Column';
    };

    const getSubmitButtonText = () => {
        return mode === FormMode.CREATE ? 'Create' : 'Update';
    };

    return (
        <Modal
            title={getModalTitle()}
            open={isModalOpen}
            onOk={handleSubmit}
            onCancel={handleCancel}
            okText={getSubmitButtonText()}
            cancelText="Cancel"
            className="column-form-modal"
        >
            <Form
                form={form}
                layout="vertical"
                name="columnForm"
            >
                <Form.Item
                    name="name"
                    label="Column Name"
                >
                    <Input
                        placeholder="Enter column name"
                        maxLength={50}
                        showCount
                        className="column-form-name-input"
                    />
                </Form.Item>
            </Form>
        </Modal>
    );
};