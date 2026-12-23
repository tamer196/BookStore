SET NOCOUNT ON;
-- Revoked (soft-deleted) rows must be gone, live ones kept: tokens 1 and 4, authorization A.
SELECT 'tokens=' + CAST((SELECT COUNT(*) FROM OpenIddictTokens WHERE Id LIKE 'bbbbbbbb-%') AS varchar(10))
     + ' live_tokens_kept=' + CAST((SELECT COUNT(*) FROM OpenIddictTokens WHERE Id IN ('bbbbbbbb-0000-0000-0000-000000000001','bbbbbbbb-0000-0000-0000-000000000004')) AS varchar(10))
     + ' authorizations=' + CAST((SELECT COUNT(*) FROM OpenIddictAuthorizations WHERE Id LIKE 'aaaaaaaa-%') AS varchar(10))
     + ' live_auth_kept=' + CAST((SELECT COUNT(*) FROM OpenIddictAuthorizations WHERE Id = 'aaaaaaaa-0000-0000-0000-00000000000a') AS varchar(10))
     + ' authors=' + CAST((SELECT COUNT(*) FROM AppAuthors) AS varchar(10))
     + ' books=' + CAST((SELECT COUNT(*) FROM AppBooks) AS varchar(10))
     + ' admin=' + CAST((SELECT COUNT(*) FROM AbpUsers WHERE UserName = 'admin' AND Email LIKE '%@example.com') AS varchar(10))
     + ' reader=' + CAST((SELECT COUNT(*) FROM AbpUsers WHERE UserName = 'reader' AND Email LIKE '%@example.com') AS varchar(10))
     + ' has_IsDeleted_column=' + CAST((SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID('OpenIddictTokens') AND name = 'IsDeleted') AS varchar(10));
