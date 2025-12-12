import React, { FC, useState } from 'react';
import { columnAPI } from "../../../services/ColumnService";
import { IColumn } from "../../../models/IColumnModels";
import { Button, Col, Row } from "antd";
import { ColumnItem } from "../Item/ColumnItem";
import { ColumnForm, FormMode } from "../Form/ColumnForm";
import { PlusSquareOutlined } from "@ant-design/icons";
import './ColumnList.scss';

export const ColumnList: FC = () => {

    const { data: columns } = columnAPI.useFetchAllColumnsQuery()
    const [deleteColumn] = columnAPI.useDeleteColumnMutation()
    const [isModalOpen, setIsModalOpen] = useState<boolean>(false);

    const handleDeleteColumn = async (column: IColumn) => {
        try {
            await deleteColumn(column.id).unwrap();
        } catch (e) {
            console.error(e);
        }
    }

    return (
        <div className="column-list">
            <Row gutter={[16, 16]} justify="start" wrap={false}>
                {columns && columns.map(column => (
                    <Col key={column.id}>
                        <ColumnItem key={column.id} deleteColumn={handleDeleteColumn} column={column} />
                    </Col>
                ))}

                <Col>
                    <Button
                        type="text"
                        icon={<PlusSquareOutlined />}
                        onClick={() => setIsModalOpen(true)}
                        className="column-list-add-btn"
                    />
                </Col>
            </Row>

            <ColumnForm
                mode={FormMode.CREATE}
                isModalOpen={isModalOpen}
                setIsModalOpen={setIsModalOpen}
            />
        </div>
    );
};