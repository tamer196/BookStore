-- Rows as the ABP 8.3 schema (before Upgrade_To_Abp_10_7_1) would hold them. IDs are fixed so the assertions can find them.
-- authorizations: A live, B soft-deleted (revoked)
INSERT INTO OpenIddictAuthorizations (Id, ExtraProperties, ConcurrencyStamp, CreationTime, IsDeleted) VALUES
 ('aaaaaaaa-0000-0000-0000-00000000000a', '{}', 'x', SYSUTCDATETIME(), 0),
 ('aaaaaaaa-0000-0000-0000-00000000000b', '{}', 'x', SYSUTCDATETIME(), 1);
-- tokens: 1 live on A (must survive), 2 soft-deleted on A, 3 live on the deleted authorization B, 4 live without authorization (must survive)
INSERT INTO OpenIddictTokens (Id, AuthorizationId, ExtraProperties, ConcurrencyStamp, CreationTime, IsDeleted) VALUES
 ('bbbbbbbb-0000-0000-0000-000000000001', 'aaaaaaaa-0000-0000-0000-00000000000a', '{}', 'x', SYSUTCDATETIME(), 0),
 ('bbbbbbbb-0000-0000-0000-000000000002', 'aaaaaaaa-0000-0000-0000-00000000000a', '{}', 'x', SYSUTCDATETIME(), 1),
 ('bbbbbbbb-0000-0000-0000-000000000003', 'aaaaaaaa-0000-0000-0000-00000000000b', '{}', 'x', SYSUTCDATETIME(), 0),
 ('bbbbbbbb-0000-0000-0000-000000000004', NULL, '{}', 'x', SYSUTCDATETIME(), 0);
