-- ============================================================
-- MIGRATION: Add working_hour and break_hour to shift table
-- Version: 1.0
-- Date: 2025-01-15
-- Author: PTThe
-- Description: 
--   - Thêm c?t working_hour (t?ng gi? làm vi?c)
--   - Thêm c?t break_hour (t?ng gi? ngh?)
--   - T?ng gi?i h?n shift_code (20?50), shift_name (50?100)
--   - Populate d? li?u t? ??ng t? start_time/end_time
-- ============================================================

USE amis_production;

-- ============================================================
-- STEP 1: BACKUP (ch?y tr??c khi migration)
-- ============================================================
-- mysqldump -u root -p amis_production > backup_shift_migration_20250115.sql

-- ============================================================
-- STEP 2: ADD NEW COLUMNS
-- ============================================================

-- Thêm working_hour (t?ng gi? làm, tính b?ng gi? th?p phân)
ALTER TABLE `shift`
ADD COLUMN `working_hour` DECIMAL(5,2) NULL 
    COMMENT 'T?ng gi? làm vi?c (tính toán ho?c nh?p th? công)';

-- Thêm break_hour (t?ng gi? ngh?, tính b?ng gi? th?p phân)
ALTER TABLE `shift`
ADD COLUMN `break_hour` DECIMAL(5,2) NULL DEFAULT 0 
    COMMENT 'T?ng gi? ngh? trong ca';

-- ============================================================
-- STEP 3: INCREASE VARCHAR LIMITS
-- ============================================================

-- T?ng gi?i h?n shift_code: 20 ? 50 ký t?
ALTER TABLE `shift`
MODIFY COLUMN `shift_code` VARCHAR(50) NOT NULL;

-- T?ng gi?i h?n shift_name: 50 ? 100 ký t?
ALTER TABLE `shift`
MODIFY COLUMN `shift_name` VARCHAR(100) NOT NULL;

-- ============================================================
-- STEP 4: POPULATE DATA FOR EXISTING RECORDS
-- ============================================================

-- Tính toán working_hour t? start_time và end_time
-- Formula: (end_time - start_time) - (break_end_time - break_start_time)
UPDATE `shift`
SET 
    `working_hour` = CASE
        -- N?u end_time < start_time ? ca qua ?êm (ví d?: 22:00 ? 06:00)
        WHEN `end_time` < `start_time` THEN
            -- Tính qua 2 ngày: (24h - start) + end
            (24 - TIME_TO_SEC(`start_time`)/3600.0) + (TIME_TO_SEC(`end_time`)/3600.0)
        ELSE
            -- Tính trong cùng ngày: end - start
            TIME_TO_SEC(TIMEDIFF(`end_time`, `start_time`)) / 3600.0
    END,
    
    `break_hour` = CASE 
        WHEN `break_start_time` IS NOT NULL AND `break_end_time` IS NOT NULL THEN
            TIME_TO_SEC(TIMEDIFF(`break_end_time`, `break_start_time`)) / 3600.0
        ELSE 
            0
    END
WHERE `is_deleted` = 0;

-- Làm tròn 2 ch? s? th?p phân
UPDATE `shift`
SET 
    `working_hour` = ROUND(`working_hour` - IFNULL(`break_hour`, 0), 2),
    `break_hour` = ROUND(`break_hour`, 2)
WHERE `is_deleted` = 0;

-- ============================================================
-- STEP 5: SET NOT NULL CONSTRAINT (sau khi populate)
-- ============================================================

-- ??t default cho records b? null (n?u có)
UPDATE `shift`
SET `working_hour` = 0
WHERE `working_hour` IS NULL;

UPDATE `shift`
SET `break_hour` = 0
WHERE `break_hour` IS NULL;

-- Thay ??i thành NOT NULL
ALTER TABLE `shift`
MODIFY COLUMN `working_hour` DECIMAL(5,2) NOT NULL DEFAULT 0
    COMMENT 'T?ng gi? làm vi?c (không tính gi? ngh?)',
MODIFY COLUMN `break_hour` DECIMAL(5,2) NOT NULL DEFAULT 0
    COMMENT 'T?ng gi? ngh? trong ca';

-- ============================================================
-- STEP 6: CREATE INDEXES FOR NEW COLUMNS
-- ============================================================

CREATE INDEX `idx_shift_working_hour` ON `shift` (`working_hour`);
CREATE INDEX `idx_shift_break_hour` ON `shift` (`break_hour`);

-- ============================================================
-- STEP 7: VERIFY MIGRATION
-- ============================================================

-- Ki?m tra structure
SELECT 
    COLUMN_NAME, 
    COLUMN_TYPE, 
    IS_NULLABLE, 
    COLUMN_DEFAULT, 
    COLUMN_COMMENT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'amis_production' 
  AND TABLE_NAME = 'shift'
  AND COLUMN_NAME IN ('working_hour', 'break_hour', 'shift_code', 'shift_name')
ORDER BY ORDINAL_POSITION;

-- Ki?m tra d? li?u
SELECT 
    shift_code,
    shift_name,
    start_time,
    end_time,
    break_start_time,
    break_end_time,
    working_hour,
    break_hour,
    (working_hour + break_hour) as total_hours
FROM `shift`
WHERE is_deleted = 0
ORDER BY created_at DESC
LIMIT 10;

-- Ki?m tra indexes
SHOW INDEX FROM `shift` WHERE Key_name LIKE 'idx_shift_%';

-- ============================================================
-- ROLLBACK SCRIPT (n?u c?n)
-- ============================================================

/*
-- Restore t? backup
-- mysql -u root -p amis_production < backup_shift_migration_20250115.sql

-- Ho?c drop columns th? công
ALTER TABLE `shift`
DROP COLUMN `working_hour`,
DROP COLUMN `break_hour`,
DROP INDEX `idx_shift_working_hour`,
DROP INDEX `idx_shift_break_hour`;

ALTER TABLE `shift`
MODIFY COLUMN `shift_code` VARCHAR(20) NOT NULL,
MODIFY COLUMN `shift_name` VARCHAR(50) NOT NULL;
*/

-- ============================================================
-- MIGRATION COMPLETE
-- ============================================================

SELECT 'Migration completed successfully!' AS Status;
SELECT COUNT(*) AS TotalShifts FROM `shift` WHERE is_deleted = 0;
SELECT COUNT(*) AS ShiftsWithWorkingHour FROM `shift` WHERE working_hour > 0 AND is_deleted = 0;
