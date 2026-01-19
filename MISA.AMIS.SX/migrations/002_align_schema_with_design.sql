-- ============================================================
-- MIGRATION: Align database with new schema design
-- Version: 2.0
-- Date: 2025-01-15
-- Author: PTThe
-- Description: 
--   - S?a b?ng tenant, user, shift cho kh?p schema m?i
--   - ??i tên b?ng app_user ? user
--   - ??i tên c?t: id ? tenant_id/user_id/shift_id
--   - ??i tên c?t: status ? shift_status
--   - ??i tên c?t: username ? user_name
--   - Thay ??i data types: CHAR(36) ? VARCHAR(36), TIMESTAMP ? DATETIME
--   - T?ng gi?i h?n shift_name: 100 ? 255
-- ============================================================

USE amis_production;

-- ============================================================
-- STEP 0: BACKUP (QUAN TR?NG!)
-- ============================================================
-- mysqldump -u root -p amis_production > backup_before_schema_alignment_20250115.sql

-- ============================================================
-- STEP 1: DROP FOREIGN KEYS (?? s?a c?u trúc)
-- ============================================================

ALTER TABLE `shift` DROP FOREIGN KEY IF EXISTS `fk_shift_tenant`;
ALTER TABLE `shift` DROP FOREIGN KEY IF EXISTS `fk_shift_created_by`;
ALTER TABLE `shift` DROP FOREIGN KEY IF EXISTS `fk_shift_updated_by`;
ALTER TABLE `app_user` DROP FOREIGN KEY IF EXISTS `fk_user_tenant`;

-- ============================================================
-- STEP 2: RENAME TABLE app_user ? user
-- ============================================================

RENAME TABLE `app_user` TO `user`;

-- ============================================================
-- STEP 3: MODIFY TENANT TABLE
-- ============================================================

-- Rename id ? tenant_id
ALTER TABLE `tenant`
CHANGE COLUMN `id` `tenant_id` VARCHAR(36) NOT NULL;

-- Drop unnecessary columns
ALTER TABLE `tenant`
DROP COLUMN IF EXISTS `tenant_code`,
DROP COLUMN IF EXISTS `is_active`,
DROP COLUMN IF EXISTS `updated_at`;

-- Change TIMESTAMP to DATETIME
ALTER TABLE `tenant`
MODIFY COLUMN `created_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP;

-- ============================================================
-- STEP 4: MODIFY USER TABLE
-- ============================================================

-- Rename id ? user_id
ALTER TABLE `user`
CHANGE COLUMN `id` `user_id` VARCHAR(36) NOT NULL;

-- Rename username ? user_name
ALTER TABLE `user`
CHANGE COLUMN `username` `user_name` VARCHAR(100) NOT NULL;

-- Change tenant_id type
ALTER TABLE `user`
MODIFY COLUMN `tenant_id` VARCHAR(36) NOT NULL;

-- Drop unnecessary columns
ALTER TABLE `user`
DROP COLUMN IF EXISTS `is_active`,
DROP COLUMN IF EXISTS `updated_at`;

-- Change TIMESTAMP to DATETIME
ALTER TABLE `user`
MODIFY COLUMN `created_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP;

-- ============================================================
-- STEP 5: MODIFY SHIFT TABLE
-- ============================================================

-- Option A: Keep GUID (RECOMMENDED for existing data)
-- Ch? ??i tên: id ? shift_id
ALTER TABLE `shift`
CHANGE COLUMN `id` `shift_id` VARCHAR(36) NOT NULL;

-- Option B: Change to BIGINT AUTO_INCREMENT (BREAKING CHANGE)
-- Ph?i migrate data n?u ch?n option này
/*
-- T?o b?ng m?i
CREATE TABLE `shift_new` (
    `shift_id` BIGINT AUTO_INCREMENT PRIMARY KEY,
    `tenant_id` VARCHAR(36) NOT NULL,
    -- ... (copy t?t c? columns)
);

-- Copy data v?i mapping m?i
INSERT INTO `shift_new` (tenant_id, shift_code, ...)
SELECT tenant_id, shift_code, ...
FROM `shift`;

-- Drop old table
DROP TABLE `shift`;

-- Rename new table
RENAME TABLE `shift_new` TO `shift`;
*/

-- ??i tên status ? shift_status
ALTER TABLE `shift`
CHANGE COLUMN `status` `shift_status` TINYINT(1) NOT NULL DEFAULT 1;

-- T?ng gi?i h?n shift_name: 100 ? 255
ALTER TABLE `shift`
MODIFY COLUMN `shift_name` VARCHAR(255) NOT NULL;

-- Change tenant_id, created_by, updated_by types
ALTER TABLE `shift`
MODIFY COLUMN `tenant_id` VARCHAR(36) NOT NULL,
MODIFY COLUMN `created_by` VARCHAR(36) NOT NULL,
MODIFY COLUMN `updated_by` VARCHAR(36) NULL;

-- Change TIMESTAMP to DATETIME
ALTER TABLE `shift`
MODIFY COLUMN `created_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
MODIFY COLUMN `updated_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP;

-- Gi? l?i description và is_deleted (useful features)
-- Không thay ??i

-- ============================================================
-- STEP 6: ADD FOREIGN KEYS BACK
-- ============================================================

-- user.tenant_id ? tenant.tenant_id
ALTER TABLE `user`
ADD CONSTRAINT `fk_user_tenant`
FOREIGN KEY (`tenant_id`) REFERENCES `tenant`(`tenant_id`)
ON DELETE RESTRICT
ON UPDATE CASCADE;

-- shift.tenant_id ? tenant.tenant_id
ALTER TABLE `shift`
ADD CONSTRAINT `fk_shift_tenant`
FOREIGN KEY (`tenant_id`) REFERENCES `tenant`(`tenant_id`)
ON DELETE RESTRICT
ON UPDATE CASCADE;

-- shift.created_by ? user.user_id
ALTER TABLE `shift`
ADD CONSTRAINT `fk_shift_created_by`
FOREIGN KEY (`created_by`) REFERENCES `user`(`user_id`)
ON DELETE RESTRICT
ON UPDATE CASCADE;

-- shift.updated_by ? user.user_id
ALTER TABLE `shift`
ADD CONSTRAINT `fk_shift_updated_by`
FOREIGN KEY (`updated_by`) REFERENCES `user`(`user_id`)
ON DELETE RESTRICT
ON UPDATE CASCADE;

-- ============================================================
-- STEP 7: UPDATE SEED DATA
-- ============================================================

-- Update tenant default ID
UPDATE `tenant`
SET `tenant_id` = 'DEFAULT'
WHERE `tenant_id` = '11111111-1111-1111-1111-111111111111';

-- Update user default ID
UPDATE `user`
SET `user_id` = 'SYSTEM',
    `tenant_id` = 'DEFAULT'
WHERE `user_id` = '22222222-2222-2222-2222-222222222222';

-- Update shift references
UPDATE `shift`
SET `tenant_id` = 'DEFAULT'
WHERE `tenant_id` = '11111111-1111-1111-1111-111111111111';

UPDATE `shift`
SET `created_by` = 'SYSTEM'
WHERE `created_by` = '22222222-2222-2222-2222-222222222222';

UPDATE `shift`
SET `updated_by` = 'SYSTEM'
WHERE `updated_by` = '22222222-2222-2222-2222-222222222222';

-- ============================================================
-- STEP 8: UPDATE UNIQUE CONSTRAINTS
-- ============================================================

-- Drop old constraint if exists
ALTER TABLE `shift` DROP INDEX IF EXISTS `uq_shift_code`;

-- Add new constraint
ALTER TABLE `shift`
ADD CONSTRAINT `uq_shift_code`
UNIQUE (`tenant_id`, `shift_code`);

-- ============================================================
-- STEP 9: VERIFY SCHEMA
-- ============================================================

-- Check tenant structure
DESC `tenant`;

-- Check user structure
DESC `user`;

-- Check shift structure
DESC `shift`;

-- Check foreign keys
SELECT 
    CONSTRAINT_NAME,
    TABLE_NAME,
    COLUMN_NAME,
    REFERENCED_TABLE_NAME,
    REFERENCED_COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'amis_production'
  AND REFERENCED_TABLE_NAME IS NOT NULL
ORDER BY TABLE_NAME, CONSTRAINT_NAME;

-- Check data
SELECT 'Tenants:' AS Info, COUNT(*) AS Count FROM `tenant`;
SELECT 'Users:' AS Info, COUNT(*) AS Count FROM `user`;
SELECT 'Shifts:' AS Info, COUNT(*) AS Count FROM `shift` WHERE `is_deleted` = 0;

-- ============================================================
-- ROLLBACK SCRIPT (n?u c?n)
-- ============================================================

/*
-- Restore t? backup
mysql -u root -p amis_production < backup_before_schema_alignment_20250115.sql
*/

-- ============================================================
-- MIGRATION COMPLETE
-- ============================================================

SELECT 'Schema alignment migration completed!' AS Status;

-- Expected output:
-- tenant: tenant_id (VARCHAR 36), tenant_name, created_at
-- user: user_id (VARCHAR 36), tenant_id, user_name, full_name, email, created_at
-- shift: shift_id (VARCHAR 36), tenant_id, ..., shift_status, ..., created_at, updated_at
