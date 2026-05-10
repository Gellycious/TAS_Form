SELECT
    tf.TAR_FormID,
    tf.WorkOrderNo,
    d.DepartmentName,
    tf.RequestedBy,
    tf.ApprovedBy,
    tf.Status
FROM TAR_Form tf

INNER JOIN Departments d
ON tf.DepartmentID = d.DepartmentID;