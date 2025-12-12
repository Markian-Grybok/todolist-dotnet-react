import React, {FC, useState} from 'react';
import {Button, Checkbox, ColorPicker, Form, Input, Space, Tag} from "antd";
import {labelAPI} from "../../../services/LabelService";
import {PlusOutlined, CloseOutlined} from "@ant-design/icons";
import {ILabelCreate} from "../../../models/ILabelModels";
import './LabelForm.scss';

interface LabelFormProps {
    selectedLabels: number[];
    setSelectedLabels: (labels: number[]) => void;
}

export const LabelForm: FC<LabelFormProps> = ({selectedLabels, setSelectedLabels}) => {

    const DEFAULT_COLOR = '#1890ff';
    const [newLabel, setNewLabel] = useState<ILabelCreate>({name: '', color: DEFAULT_COLOR});

    const {data: labels} = labelAPI.useFetchAllLabelsQuery();
    const [createLabel] = labelAPI.useCreateLabelMutation();
    const [deleteLabel] = labelAPI.useDeleteLabelMutation();

    const handleLabelToggle = (labelId: number, checked: boolean) => {
        checked ?
            setSelectedLabels([...selectedLabels, labelId])
            : setSelectedLabels(selectedLabels.filter(id => id !== labelId));
    };

    const handleAddNewLabel = async () => {
        if (newLabel.name.trim()) {
            try {
                await createLabel(newLabel).unwrap();
                setNewLabel({name: '', color: DEFAULT_COLOR});
            } catch (error) {
                console.error('Failed to create label:', error);
            }
        }
    };

    const handleDeleteLabel = async (labelId: number, e: React.MouseEvent) => {
        e.stopPropagation();

        try {
            await deleteLabel(labelId).unwrap();
            setSelectedLabels(selectedLabels.filter(id => id !== labelId));
        } catch (error) {
            console.error('Failed to delete label:', error);
        }
    };

    const handleColorChange = (color: any) => {
        setNewLabel(prev => ({...prev, color: color.toHexString()}));
    };

    const handleNameChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setNewLabel(prev => ({...prev, name: e.target.value}));
    };

    return (
        <div className="label-form">
            <Form.Item label="Tags">
                {/* Секція додавання нового лейблу */}
                <div className="label-form__new-label-container">
                    <Space direction="vertical" className="label-form__space-container" size="middle">
                        <div className="label-form__section-title">Add New Tag</div>

                        <Space.Compact className="label-form__input-group">
                            <Input
                                placeholder="Enter tag name"
                                value={newLabel.name}
                                onChange={handleNameChange}
                                onPressEnter={handleAddNewLabel}
                                className="label-form__name-input"
                            />
                            <ColorPicker
                                value={newLabel.color}
                                onChange={handleColorChange}
                                showText
                            />
                            <Button
                                type="primary"
                                icon={<PlusOutlined />}
                                onClick={handleAddNewLabel}
                                disabled={!newLabel.name.trim()}
                            >
                                Add
                            </Button>
                        </Space.Compact>

                        {/* Попередній перегляд нового лейблу */}
                        {newLabel.name.trim() && (
                            <div className="label-form__preview-container">
                                <span className="label-form__preview-label">Preview:</span>
                                <Tag color={newLabel.color}>{newLabel.name}</Tag>
                            </div>
                        )}
                    </Space>
                </div>

                {/* Список існуючих лейблів */}
                <div className="label-form__labels-list-container">
                    <Space direction="vertical" className="label-form__labels-list">
                        {labels && labels.map((label) => (
                            <div key={label.id} className="label-form__label-item">
                                <Space>
                                    <Checkbox
                                        checked={selectedLabels.includes(label.id)}
                                        onChange={(e) => handleLabelToggle(label.id, e.target.checked)}
                                    />
                                    <Tag color={label.color || '#1890ff'}>{label.name}</Tag>
                                </Space>
                                <Button
                                    type="text"
                                    danger
                                    size="small"
                                    icon={<CloseOutlined />}
                                    onClick={(e) => handleDeleteLabel(label.id, e)}
                                    className="label-form__delete-button"
                                />
                            </div>
                        ))}
                    </Space>
                </div>
            </Form.Item>
        </div>
    );
};