INSERT INTO UserAccounts (FirstName, LastName, Email, PasswordHash, Role, IsActive)
VALUES (
    'Roniel',
    'Emanuel',
    'roniele@primesoft.com',
    'K7gNU3sdo+OL0wNhqoVWhr3g6s1xYv72ol/pe/Unols=',
    'Admin',
    1
);
select *from UserAccounts;

DELETE FROM UserAccounts WHERE Email = 'admin@primesoft.com';

INSERT INTO UserAccounts (FirstName, LastName, Email, PasswordHash, Role, IsActive)
VALUES (
    'System',
    'Administrator',
    'admin@primesoft.com',
    'K7gNU3sdo+OL0wNhqoVWhr3g6s1xYv72ol/pe/Unols=',
    'Admin',
    1
);

UPDATE UserAccounts
SET PasswordHash = 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE='
WHERE Email = 'admin@primesoft.com';