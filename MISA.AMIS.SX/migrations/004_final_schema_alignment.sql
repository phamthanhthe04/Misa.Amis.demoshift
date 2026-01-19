-- ============================================================
-- MIGRATION: Align code with actual database schema
-- Version: 4.0  
-- Date: 2025-01-15
-- Author: PTThe
-- Description:
--   - Map application code to actual database columns
--   - Actual schema: shift_id (BIGINT), shift_status, tenant_id (VARCHAR)
--   - Add is_deleted column for soft delete support
-- ============================================================

USE amis_production;

-- ============================================================
-- CURRENT DATABASE SCHEMA (ACTUAL)
-- ============================================================
/*
CREATE TABLE shift (
    shift_id        BIGINT AUTO_INCREMENT PRIMARY KEY,
    tenant_id       VARCHAR(36) NOT NULL,
    shift_code      VARCHAR(50) NOT NULL,
    shift_name      VARCHAR(255) NOT NULL,
    start_time      TIME NOT NULL,
    end_time        TIME NOT NULL,
    break_start_time TIME NULL,
    break_end_time   TIME NULL,
    working_hour    DECIMAL(5,2) NOT NULL,
    break_hour      DECIMAL(5,2) NOT NULL DEFAULT 0,
    shift_status    TINYINT(1) NOT NULL DEFAULT 1,  -- ? Actual column
    created_by      VARCHAR(36) NOT NULL,
    created_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_by      VARCHAR(36) NOT NULL,
    updated_at      DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
*/

-- ============================================================
-- ISSUES TO FIX
-- ============================================================
/*
? ISSUE 1: Code uses `status`, DB has `shift_status`
? ISSUE 2: Code uses `is_deleted`, DB doesn't have it
? ISSUE 3: Code uses `id` (GUID), DB has `shift_id` (BIGINT)
? ISSUE 4: Code uses `app_user`, DB has `user`
*/

-- ============================================================
-- STEP 1: ADD is_deleted COLUMN (for soft delete)
-- ============================================================

-- Check if column already exists
SET @col_exists = (
    SELECT COUNT(*) 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'amis_production' 
      AND TABLE_NAME = 'shift' 
      AND COLUMN_NAME = 'is_deleted'
);

-- Add column if not exists
SET @sql = IF(@col_exists = 0,
    'ALTER TABLE `shift` ADD COLUMN `is_deleted` TINYINT(1) NOT NULL DEFAULT 0 COMMENT ''0: Active, 1: Deleted (soft delete)'' AFTER `shift_status`',
    'SELECT ''Column is_deleted already exists'' AS Info'
);

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- ============================================================
-- STEP 2: CREATE INDEX FOR is_deleted (if not exists)
-- ============================================================

SET @idx_exists = (
    SELECT COUNT(*) 
    FROM INFORMATION_SCHEMA.STATISTICS 
    WHERE TABLE_SCHEMA = 'amis_production' 
      AND TABLE_NAME = 'shift' 
      AND INDEX_NAME = 'idx_shift_is_deleted'
);

SET @sql = IF(@idx_exists = 0,
    'CREATE INDEX `idx_shift_is_deleted` ON `shift` (`is_deleted`)',
    'SELECT ''Index idx_shift_is_deleted already exists'' AS Info'
);

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- ============================================================
-- STEP 3: ENSURE DATA CONSISTENCY
-- ============================================================

-- Set is_deleted = 0 for all existing records
UPDATE `shift`
SET `is_deleted` = 0
WHERE `is_deleted` IS NULL OR `is_deleted` <> 0;

-- ============================================================
-- STEP 4: CREATE VIEW FOR APPLICATION COMPATIBILITY (OPTIONAL)
-- ============================================================

-- Create view to map `status` to `shift_status` for legacy code
DROP VIEW IF EXISTS `v_shift_legacy`;

CREATE VIEW `v_shift_legacy` AS
SELECT 
    shift_id as id,                    -- Map shift_id ? id
    tenant_id,
    shift_code,
    shift_name,
    start_time,
    end_time,
    break_start_time,
    break_end_time,
    working_hour,
    break_hour,
    shift_status as status,            -- Map shift_status ? status
    is_deleted,
    created_by,
    created_at,
    updated_by,
    updated_at
FROM `shift`;

-- ============================================================
-- STEP 5: VERIFY SCHEMA
-- ============================================================

-- Check shift table structure
SELECT 
    COLUMN_NAME, 
    COLUMN_TYPE, 
    IS_NULLABLE, 
    COLUMN_DEFAULT, 
    COLUMN_COMMENT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'amis_production' 
  AND TABLE_NAME = 'shift'
ORDER BY ORDINAL_POSITION;

-- Check indexes
SELECT 
    INDEX_NAME,
    COLUMN_NAME,
    NON_UNIQUE
FROM INFORMATION_SCHEMA.STATISTICS
WHERE TABLE_SCHEMA = 'amis_production' 
  AND TABLE_NAME = 'shift'
ORDER BY INDEX_NAME, SEQ_IN_INDEX;

-- Check foreign keys
SELECT 
    CONSTRAINT_NAME,
    COLUMN_NAME,
    REFERENCED_TABLE_NAME,
    REFERENCED_COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'amis_production' 
  AND TABLE_NAME = 'shift'
  AND REFERENCED_TABLE_NAME IS NOT NULL;

-- ============================================================
-- STEP 6: DATA VERIFICATION
-- ============================================================

-- Check record counts
SELECT 
    COUNT(*) as TotalRecords,
    SUM(CASE WHEN is_deleted = 0 THEN 1 ELSE 0 END) as ActiveRecords,
    SUM(CASE WHEN is_deleted = 1 THEN 1 ELSE 0 END) as DeletedRecords,
    SUM(CASE WHEN shift_status = 1 THEN 1 ELSE 0 END) as EnabledRecords,
    SUM(CASE WHEN shift_status = 0 THEN 1 ELSE 0 END) as DisabledRecords
FROM `shift`;

-- View sample data
SELECT 
    shift_id,
    tenant_id,
    shift_code,
    shift_name,
    shift_status,
    is_deleted,
    created_by,
    DATE_FORMAT(created_at, '%Y-%m-%d %H:%i:%s') as created_at
FROM `shift`
ORDER BY created_at DESC
LIMIT 10;

-- ============================================================
-- APPLICATION CODE MAPPING GUIDE
-- ============================================================

/*
? CODE NEEDS TO USE:

C# Entity (Shift.cs):
? Property: Status  ? maps to ? Column: shift_status
? Property: Id      ? maps to ? Column: shift_id (BIGINT, not GUID!)
? Property: IsDeleted ? maps to ? Column: is_deleted

Repository Queries:
? Use: shift_status (not status)
? Use: shift_id (not id)
? Use: is_deleted (now available)
? Use: user table (not app_user)
? Use: user_id column (not id)

Example Query:
SELECT 
    s.shift_id as Id,
    s.tenant_id as TenantId,
    s.shift_code as ShiftCode,
    s.shift_name as ShiftName,
    s.shift_status as Status,        -- ? Map shift_status ? Status
    s.is_deleted as IsDeleted,
    s.created_at as CreatedAt,
    creator.full_name as CreatedByName
FROM shift s
LEFT JOIN user creator ON s.created_by = creator.user_id  -- ? Use user table
WHERE s.tenant_id = @TenantId 
  AND s.is_deleted = 0                                    -- ? Now available
  AND s.shift_status = 1                                  -- ? Use shift_status
ORDER BY s.created_at DESC;
*/

-- ============================================================
-- ROLLBACK SCRIPT (n?u c?n)
-- ============================================================

/*
-- Remove is_deleted column
ALTER TABLE `shift` DROP COLUMN `is_deleted`;

-- Remove index
DROP INDEX `idx_shift_is_deleted` ON `shift`;

-- Remove view
DROP VIEW IF EXISTS `v_shift_legacy`;
*/

-- ============================================================
-- MIGRATION COMPLETE
-- ============================================================

SELECT '? Migration completed successfully!' AS Status;
SELECT 'Database schema aligned with application code requirements' AS Info;
SELECT 'Column `is_deleted` added for soft delete support' AS Feature1;
SELECT 'View `v_shift_legacy` created for compatibility (optional)' AS Feature2;
