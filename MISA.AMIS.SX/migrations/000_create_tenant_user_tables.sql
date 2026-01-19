-- ============================================================
-- MIGRATION: Create tenant and app_user tables with default data
-- Version: 1.0
-- Date: 2025-01-15
-- Author: PTThe
-- Description: 
--   - T?o b?ng tenant và app_user
--   - Insert d? li?u m?c ??nh cho development
--   - Tenant: "Công ty MISA"
--   - User: "Ph?m Th?"
-- ============================================================

USE amis_production;

-- ============================================================
-- STEP 1: CREATE TENANT TABLE
-- ============================================================

CREATE TABLE IF NOT EXISTS `tenant` (
    `id` CHAR(36) NOT NULL PRIMARY KEY COMMENT 'ID tenant (GUID)',
    `tenant_code` VARCHAR(50) NOT NULL COMMENT 'Mã tenant',
    `tenant_name` VARCHAR(255) NOT NULL COMMENT 'Tên tenant/công ty',
    `is_active` TINYINT(1) NOT NULL DEFAULT 1 COMMENT '1: Active, 0: Inactive',
    `created_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT 'Ngày t?o',
    `updated_at` DATETIME NULL ON UPDATE CURRENT_TIMESTAMP COMMENT 'Ngày c?p nh?t',
    UNIQUE KEY `uq_tenant_code` (`tenant_code`)
) COMMENT='B?ng tenant/công ty';

-- ============================================================
-- STEP 2: CREATE APP_USER TABLE
-- ============================================================

CREATE TABLE IF NOT EXISTS `app_user` (
    `id` CHAR(36) NOT NULL PRIMARY KEY COMMENT 'ID user (GUID)',
    `tenant_id` CHAR(36) NOT NULL COMMENT 'ID tenant',
    `username` VARCHAR(100) NOT NULL COMMENT 'Tên ??ng nh?p',
    `full_name` VARCHAR(255) NOT NULL COMMENT 'H? và tên',
    `email` VARCHAR(255) NULL COMMENT 'Email',
    `is_active` TINYINT(1) NOT NULL DEFAULT 1 COMMENT '1: Active, 0: Inactive',
    `created_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT 'Ngày t?o',
    `updated_at` DATETIME NULL ON UPDATE CURRENT_TIMESTAMP COMMENT 'Ngày c?p nh?t',
    UNIQUE KEY `uq_user_username` (`tenant_id`, `username`),
    KEY `idx_user_tenant` (`tenant_id`),
    CONSTRAINT `fk_user_tenant` FOREIGN KEY (`tenant_id`) REFERENCES `tenant`(`id`)
) COMMENT='B?ng ng??i dùng';

-- ============================================================
-- STEP 3: INSERT DEFAULT TENANT
-- ============================================================

INSERT INTO `tenant` (`id`, `tenant_code`, `tenant_name`, `is_active`) VALUES
('11111111-1111-1111-1111-111111111111', 'MISA', 'Công ty C? ph?n MISA', 1)
ON DUPLICATE KEY UPDATE 
    `tenant_name` = 'Công ty C? ph?n MISA',
    `is_active` = 1;

-- ============================================================
-- STEP 4: INSERT DEFAULT USER "Ph?m Th?"
-- ============================================================

INSERT INTO `app_user` (`id`, `tenant_id`, `username`, `full_name`, `email`, `is_active`) VALUES
('22222222-2222-2222-2222-222222222222', '11111111-1111-1111-1111-111111111111', 'phamthe', 'Ph?m Th?', 'phamthe@misa.vn', 1)
ON DUPLICATE KEY UPDATE 
    `full_name` = 'Ph?m Th?',
    `email` = 'phamthe@misa.vn',
    `is_active` = 1;

-- ============================================================
-- STEP 5: ADD FOREIGN KEYS TO SHIFT TABLE
-- ============================================================

-- Add foreign key to tenant (n?u ch?a có)
ALTER TABLE `shift`
ADD CONSTRAINT `fk_shift_tenant` 
FOREIGN KEY (`tenant_id`) REFERENCES `tenant`(`id`)
ON DELETE RESTRICT
ON UPDATE CASCADE;

-- Add foreign key to created_by (n?u ch?a có)
ALTER TABLE `shift`
ADD CONSTRAINT `fk_shift_created_by` 
FOREIGN KEY (`created_by`) REFERENCES `app_user`(`id`)
ON DELETE RESTRICT
ON UPDATE CASCADE;

-- Add foreign key to updated_by (n?u ch?a có)
ALTER TABLE `shift`
ADD CONSTRAINT `fk_shift_updated_by` 
FOREIGN KEY (`updated_by`) REFERENCES `app_user`(`id`)
ON DELETE RESTRICT
ON UPDATE CASCADE;

-- ============================================================
-- STEP 6: VERIFY DATA
-- ============================================================

SELECT 'Tenant created:' AS Info, `id`, `tenant_code`, `tenant_name` 
FROM `tenant` 
WHERE `id` = '11111111-1111-1111-1111-111111111111';

SELECT 'User created:' AS Info, `id`, `username`, `full_name`, `email` 
FROM `app_user` 
WHERE `id` = '22222222-2222-2222-2222-222222222222';

-- ============================================================
-- STEP 7: UPDATE EXISTING SHIFT RECORDS (n?u có)
-- ============================================================

-- Update shifts không có tenant_id
UPDATE `shift`
SET `tenant_id` = '11111111-1111-1111-1111-111111111111'
WHERE `tenant_id` IS NULL OR `tenant_id` = '';

-- Update shifts không có created_by
UPDATE `shift`
SET `created_by` = '22222222-2222-2222-2222-222222222222'
WHERE `created_by` IS NULL OR `created_by` = '';

-- ============================================================
-- ROLLBACK SCRIPT (n?u c?n)
-- ============================================================

/*
-- Remove foreign keys
ALTER TABLE `shift` DROP FOREIGN KEY `fk_shift_tenant`;
ALTER TABLE `shift` DROP FOREIGN KEY `fk_shift_created_by`;
ALTER TABLE `shift` DROP FOREIGN KEY `fk_shift_updated_by`;

-- Drop tables
DROP TABLE IF EXISTS `app_user`;
DROP TABLE IF EXISTS `tenant`;
*/

-- ============================================================
-- MIGRATION COMPLETE
-- ============================================================

SELECT 'Migration completed successfully!' AS Status;
