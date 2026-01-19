-- ============================================================
-- MIGRATION: Add is_deleted column for soft delete support
-- Version: 3.0
-- Date: 2025-01-15
-- Author: PTThe
-- Description: 
--   - Add is_deleted column to shift table for soft delete
--   - This column is used by application code but not in original schema
-- ============================================================

USE amis_production;

-- ============================================================
-- STEP 1: ADD is_deleted COLUMN
-- ============================================================

ALTER TABLE `shift`
ADD COLUMN `is_deleted` TINYINT(1) NOT NULL DEFAULT 0 
    COMMENT '0: Active, 1: Deleted (soft delete)'
AFTER `shift_status`;

-- ============================================================
-- STEP 2: CREATE INDEX FOR PERFORMANCE
-- ============================================================

CREATE INDEX `idx_shift_is_deleted` ON `shift` (`is_deleted`);

-- ============================================================
-- STEP 3: UPDATE EXISTING RECORDS (ensure all are active)
-- ============================================================

UPDATE `shift`
SET `is_deleted` = 0
WHERE `is_deleted` IS NULL;

-- ============================================================
-- STEP 4: VERIFY
-- ============================================================

-- Check column exists
SELECT 
    COLUMN_NAME, 
    COLUMN_TYPE, 
    IS_NULLABLE, 
    COLUMN_DEFAULT, 
    COLUMN_COMMENT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'amis_production' 
  AND TABLE_NAME = 'shift'
  AND COLUMN_NAME = 'is_deleted';

-- Check all records
SELECT COUNT(*) as TotalRecords, 
       SUM(CASE WHEN is_deleted = 0 THEN 1 ELSE 0 END) as ActiveRecords,
       SUM(CASE WHEN is_deleted = 1 THEN 1 ELSE 0 END) as DeletedRecords
FROM `shift`;

-- View sample data
SELECT 
    shift_id,
    tenant_id,
    shift_code,
    shift_name,
    shift_status,
    is_deleted,
    created_at
FROM `shift`
LIMIT 10;

-- ============================================================
-- ROLLBACK SCRIPT (n?u c?n)
-- ============================================================

/*
DROP INDEX `idx_shift_is_deleted` ON `shift`;
ALTER TABLE `shift` DROP COLUMN `is_deleted`;
*/

-- ============================================================
-- MIGRATION COMPLETE
-- ============================================================

SELECT 'is_deleted column added successfully!' AS Status;
SELECT 'Now the application code can use soft delete feature' AS Info;
