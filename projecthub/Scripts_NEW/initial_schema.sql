IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Modules] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_Modules] PRIMARY KEY ([Id])
);

CREATE TABLE [Roles] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);

CREATE TABLE [Societes] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NULL,
    [PlanAbonnement] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Societes] PRIMARY KEY ([Id])
);

CREATE TABLE [TypesPointage] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_TypesPointage] PRIMARY KEY ([Id])
);

CREATE TABLE [TypesUtilisateurs] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_TypesUtilisateurs] PRIMARY KEY ([Id])
);

CREATE TABLE [Permissions] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [ModuleId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Permissions_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [Modules] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Permissions_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Utilisateurs] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [Email] nvarchar(450) NOT NULL,
    [MotDePasse] nvarchar(max) NOT NULL,
    [Cv] nvarchar(max) NULL,
    [TypeUtilisateurId] nvarchar(450) NOT NULL,
    [SocieteId] nvarchar(450) NULL,
    [RoleId] nvarchar(450) NULL,
    [Actif] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Utilisateurs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Utilisateurs_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Utilisateurs_Societes_SocieteId] FOREIGN KEY ([SocieteId]) REFERENCES [Societes] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Utilisateurs_TypesUtilisateurs_TypeUtilisateurId] FOREIGN KEY ([TypeUtilisateurId]) REFERENCES [TypesUtilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ApplicationsCandidat] (
    [Id] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [AppliedAt] datetime2 NOT NULL,
    [Statut] nvarchar(max) NOT NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_ApplicationsCandidat] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ApplicationsCandidat_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Pointages] (
    [Id] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [TypeId] nvarchar(450) NOT NULL,
    [Date] datetime2 NOT NULL,
    [HeureEntree] time NOT NULL,
    [HeureSortie] time NOT NULL,
    [Duree] float NOT NULL,
    [Note] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_Pointages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Pointages_TypesPointage_TypeId] FOREIGN KEY ([TypeId]) REFERENCES [TypesPointage] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Pointages_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Projets] (
    [Id] nvarchar(450) NOT NULL,
    [Nom] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [StartDate] datetime2 NOT NULL,
    [FinDate] datetime2 NULL,
    [Status] nvarchar(max) NOT NULL,
    [Priorite] nvarchar(max) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [Actif] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Projets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Projets_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [MembresDuProjet] (
    [Id] nvarchar(450) NOT NULL,
    [ProjetId] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [RoleProjet] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_MembresDuProjet] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MembresDuProjet_Projets_ProjetId] FOREIGN KEY ([ProjetId]) REFERENCES [Projets] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MembresDuProjet_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ProjetUtilisateurs] (
    [Id] nvarchar(450) NOT NULL,
    [ProjetId] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_ProjetUtilisateurs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProjetUtilisateurs_Projets_ProjetId] FOREIGN KEY ([ProjetId]) REFERENCES [Projets] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProjetUtilisateurs_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Taches] (
    [Id] nvarchar(450) NOT NULL,
    [ProjetId] nvarchar(450) NOT NULL,
    [Titre] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Statut] nvarchar(max) NOT NULL,
    [Priorite] nvarchar(max) NOT NULL,
    [DateLimite] datetime2 NULL,
    [TempsEstime] float NULL,
    [TempsReel] float NULL,
    [DevComment] nvarchar(max) NULL,
    [TestComment] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Taches] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Taches_Projets_ProjetId] FOREIGN KEY ([ProjetId]) REFERENCES [Projets] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Attachements] (
    [Id] nvarchar(450) NOT NULL,
    [TacheId] nvarchar(450) NOT NULL,
    [ProjetId] nvarchar(max) NOT NULL,
    [CheminDuFichier] nvarchar(max) NOT NULL,
    [TypeDeFichier] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_Attachements] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Attachements_Taches_TacheId] FOREIGN KEY ([TacheId]) REFERENCES [Taches] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [SousTaches] (
    [Id] nvarchar(450) NOT NULL,
    [TacheId] nvarchar(450) NOT NULL,
    [Titre] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Statut] nvarchar(max) NOT NULL,
    [Priorite] nvarchar(max) NOT NULL,
    [DevComment] nvarchar(max) NULL,
    [TestComment] nvarchar(max) NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_SousTaches] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SousTaches_Taches_TacheId] FOREIGN KEY ([TacheId]) REFERENCES [Taches] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [TacheAssignations] (
    [Id] nvarchar(450) NOT NULL,
    [TacheId] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [Actif] bit NOT NULL,
    CONSTRAINT [PK_TacheAssignations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TacheAssignations_Taches_TacheId] FOREIGN KEY ([TacheId]) REFERENCES [Taches] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TacheAssignations_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Nom') AND [object_id] = OBJECT_ID(N'[Modules]'))
    SET IDENTITY_INSERT [Modules] ON;
INSERT INTO [Modules] ([Id], [Actif], [Nom])
VALUES (N'module-proj', CAST(1 AS bit), N'Projets'),
(N'module-task', CAST(1 AS bit), N'Tâches'),
(N'module-user', CAST(1 AS bit), N'Utilisateurs');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Nom') AND [object_id] = OBJECT_ID(N'[Modules]'))
    SET IDENTITY_INSERT [Modules] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Nom') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] ON;
INSERT INTO [Roles] ([Id], [Actif], [Nom])
VALUES (N'role-admin', CAST(1 AS bit), N'Administrateur'),
(N'role-chef', CAST(1 AS bit), N'Chef de Projet'),
(N'role-dev', CAST(1 AS bit), N'Développeur'),
(N'role-user', CAST(1 AS bit), N'Utilisateur');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Nom') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Address', N'CreatedAt', N'Nom', N'PlanAbonnement') AND [object_id] = OBJECT_ID(N'[Societes]'))
    SET IDENTITY_INSERT [Societes] ON;
INSERT INTO [Societes] ([Id], [Actif], [Address], [CreatedAt], [Nom], [PlanAbonnement])
VALUES (N'societe-main', CAST(1 AS bit), N'Tunis, Tunisie', '2026-03-15T03:10:11.4633179Z', N'ProjectHub Corp', N'Enterprise');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Address', N'CreatedAt', N'Nom', N'PlanAbonnement') AND [object_id] = OBJECT_ID(N'[Societes]'))
    SET IDENTITY_INSERT [Societes] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Description', N'Nom') AND [object_id] = OBJECT_ID(N'[TypesUtilisateurs]'))
    SET IDENTITY_INSERT [TypesUtilisateurs] ON;
INSERT INTO [TypesUtilisateurs] ([Id], [Actif], [Description], [Nom])
VALUES (N'type-admin', CAST(1 AS bit), N'Administrateur', N'Admin'),
(N'type-chef', CAST(1 AS bit), N'Chef de projet', N'ChefProjet'),
(N'type-dev', CAST(1 AS bit), N'Développeur', N'Developer'),
(N'type-superadmin', CAST(1 AS bit), N'Super administrateur système', N'SuperAdmin'),
(N'type-test', CAST(1 AS bit), N'Testeur', N'Tester'),
(N'type-user', CAST(1 AS bit), N'Candidat RH', N'RH_Applicant');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Description', N'Nom') AND [object_id] = OBJECT_ID(N'[TypesUtilisateurs]'))
    SET IDENTITY_INSERT [TypesUtilisateurs] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'CreatedAt', N'Cv', N'Email', N'MotDePasse', N'Nom', N'RoleId', N'SocieteId', N'TypeUtilisateurId') AND [object_id] = OBJECT_ID(N'[Utilisateurs]'))
    SET IDENTITY_INSERT [Utilisateurs] ON;
INSERT INTO [Utilisateurs] ([Id], [Actif], [CreatedAt], [Cv], [Email], [MotDePasse], [Nom], [RoleId], [SocieteId], [TypeUtilisateurId])
VALUES (N'user-admin', CAST(1 AS bit), '2026-03-15T03:10:11.6269539Z', NULL, N'admin@projecthub.com', N'$2a$11$0h0ExpBUSLWIUXLFXWxT8OHsPWlUA3vKmY295stclIbyu1FBqXKtW', N'Admin User', N'role-admin', N'societe-main', N'type-admin'),
(N'user-john', CAST(1 AS bit), '2026-03-15T03:10:11.7430924Z', NULL, N'ahmed@projecthub.com', N'$2a$11$SmmjaXOmkWXxD/npsHEoQuhoNBAW8pVdZE0MocifY8uOudw2q0r3q', N'Ahmed Hajri', N'role-chef', N'societe-main', N'type-chef'),
(N'user-superadmin', CAST(1 AS bit), '2026-03-15T03:10:11.4634753Z', NULL, N'superadmin@projecthub.com', N'$2a$11$wuIZCQghRN7zyECgab/ju.pccOucHYbwRR.8cjnW9UYp3inmwq4ze', N'Super Admin', N'role-admin', N'societe-main', N'type-superadmin');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'CreatedAt', N'Cv', N'Email', N'MotDePasse', N'Nom', N'RoleId', N'SocieteId', N'TypeUtilisateurId') AND [object_id] = OBJECT_ID(N'[Utilisateurs]'))
    SET IDENTITY_INSERT [Utilisateurs] OFF;

CREATE INDEX [IX_ApplicationsCandidat_UtilisateurId] ON [ApplicationsCandidat] ([UtilisateurId]);

CREATE INDEX [IX_Attachements_TacheId] ON [Attachements] ([TacheId]);

CREATE INDEX [IX_MembresDuProjet_ProjetId] ON [MembresDuProjet] ([ProjetId]);

CREATE INDEX [IX_MembresDuProjet_UtilisateurId] ON [MembresDuProjet] ([UtilisateurId]);

CREATE INDEX [IX_Permissions_ModuleId] ON [Permissions] ([ModuleId]);

CREATE INDEX [IX_Permissions_RoleId] ON [Permissions] ([RoleId]);

CREATE INDEX [IX_Pointages_TypeId] ON [Pointages] ([TypeId]);

CREATE INDEX [IX_Pointages_UtilisateurId] ON [Pointages] ([UtilisateurId]);

CREATE INDEX [IX_Projets_UtilisateurId] ON [Projets] ([UtilisateurId]);

CREATE INDEX [IX_ProjetUtilisateurs_ProjetId] ON [ProjetUtilisateurs] ([ProjetId]);

CREATE INDEX [IX_ProjetUtilisateurs_UtilisateurId] ON [ProjetUtilisateurs] ([UtilisateurId]);

CREATE INDEX [IX_SousTaches_TacheId] ON [SousTaches] ([TacheId]);

CREATE INDEX [IX_TacheAssignations_TacheId] ON [TacheAssignations] ([TacheId]);

CREATE INDEX [IX_TacheAssignations_UtilisateurId] ON [TacheAssignations] ([UtilisateurId]);

CREATE INDEX [IX_Taches_ProjetId] ON [Taches] ([ProjetId]);

CREATE UNIQUE INDEX [IX_Utilisateurs_Email] ON [Utilisateurs] ([Email]);

CREATE INDEX [IX_Utilisateurs_RoleId] ON [Utilisateurs] ([RoleId]);

CREATE INDEX [IX_Utilisateurs_SocieteId] ON [Utilisateurs] ([SocieteId]);

CREATE INDEX [IX_Utilisateurs_TypeUtilisateurId] ON [Utilisateurs] ([TypeUtilisateurId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315031012_InitialCreate', N'9.0.0');

CREATE TABLE [ChatMessages] (
    [Id] nvarchar(450) NOT NULL,
    [SenderId] nvarchar(450) NOT NULL,
    [ReceiverId] nvarchar(450) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [SentAt] datetime2 NOT NULL,
    [IsRead] bit NOT NULL,
    CONSTRAINT [PK_ChatMessages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ChatMessages_Utilisateurs_ReceiverId] FOREIGN KEY ([ReceiverId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ChatMessages_Utilisateurs_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

UPDATE [Societes] SET [CreatedAt] = '2026-03-15T03:56:46.7609214Z'
WHERE [Id] = N'societe-main';
SELECT @@ROWCOUNT;


UPDATE [Utilisateurs] SET [CreatedAt] = '2026-03-15T03:56:46.9229834Z', [MotDePasse] = N'$2a$11$fMDB6Ii5ZBoE3Z1kzZWvheJtX6fetOouta70xHP/SOWamVpPlY29K'
WHERE [Id] = N'user-admin';
SELECT @@ROWCOUNT;


UPDATE [Utilisateurs] SET [CreatedAt] = '2026-03-15T03:56:47.0399114Z', [MotDePasse] = N'$2a$11$PcF2yy78tEmzjoRJq8hpieCHsqr9IV0.fXnm5FTNBEVoBbknUl7l.'
WHERE [Id] = N'user-john';
SELECT @@ROWCOUNT;


UPDATE [Utilisateurs] SET [CreatedAt] = '2026-03-15T03:56:46.7610755Z', [MotDePasse] = N'$2a$11$dKO8L9jXrmGtesJR9j57duwkHug6SJExTILsz232svcFj90z0ga4C'
WHERE [Id] = N'user-superadmin';
SELECT @@ROWCOUNT;


CREATE INDEX [IX_ChatMessages_ReceiverId] ON [ChatMessages] ([ReceiverId]);

CREATE INDEX [IX_ChatMessages_SenderId] ON [ChatMessages] ([SenderId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315035647_AddChatAndTacheUpdates', N'9.0.0');

CREATE TABLE [Absences] (
    [Id] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [Date] datetime2 NOT NULL,
    [Justification] nvarchar(max) NULL,
    [Justifie] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Absences] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Absences_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Conges] (
    [Id] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [DateDebut] datetime2 NOT NULL,
    [DateFin] datetime2 NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Statut] nvarchar(max) NOT NULL,
    [Motif] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Conges] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Conges_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Notifications] (
    [Id] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [Titre] nvarchar(max) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [Link] nvarchar(max) NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Tests] (
    [Id] nvarchar(450) NOT NULL,
    [Titre] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Categorie] nvarchar(max) NOT NULL,
    [DureeMinutes] int NOT NULL,
    [Actif] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Tests] PRIMARY KEY ([Id])
);

CREATE TABLE [Questions] (
    [Id] nvarchar(450) NOT NULL,
    [TestId] nvarchar(450) NOT NULL,
    [Enonce] nvarchar(max) NOT NULL,
    [Points] int NOT NULL,
    CONSTRAINT [PK_Questions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Questions_Tests_TestId] FOREIGN KEY ([TestId]) REFERENCES [Tests] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [TestPassations] (
    [Id] nvarchar(450) NOT NULL,
    [TestId] nvarchar(450) NOT NULL,
    [UtilisateurId] nvarchar(450) NOT NULL,
    [Score] float NOT NULL,
    [CompletedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_TestPassations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TestPassations_Tests_TestId] FOREIGN KEY ([TestId]) REFERENCES [Tests] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TestPassations_Utilisateurs_UtilisateurId] FOREIGN KEY ([UtilisateurId]) REFERENCES [Utilisateurs] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Options] (
    [Id] nvarchar(450) NOT NULL,
    [QuestionId] nvarchar(450) NOT NULL,
    [Texte] nvarchar(max) NOT NULL,
    [EstCorrecte] bit NOT NULL,
    CONSTRAINT [PK_Options] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Options_Questions_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [Questions] ([Id]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Nom') AND [object_id] = OBJECT_ID(N'[Modules]'))
    SET IDENTITY_INSERT [Modules] ON;
INSERT INTO [Modules] ([Id], [Actif], [Nom])
VALUES (N'module-rh', CAST(1 AS bit), N'RH'),
(N'module-test', CAST(1 AS bit), N'Évaluations');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Nom') AND [object_id] = OBJECT_ID(N'[Modules]'))
    SET IDENTITY_INSERT [Modules] OFF;

UPDATE [Societes] SET [CreatedAt] = '2026-03-15T04:03:05.9744919Z'
WHERE [Id] = N'societe-main';
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Categorie', N'CreatedAt', N'Description', N'DureeMinutes', N'Titre') AND [object_id] = OBJECT_ID(N'[Tests]'))
    SET IDENTITY_INSERT [Tests] ON;
INSERT INTO [Tests] ([Id], [Actif], [Categorie], [CreatedAt], [Description], [DureeMinutes], [Titre])
VALUES (N'test-tech-1', CAST(1 AS bit), N'Technique', '2026-03-15T04:03:06.3587495Z', N'Évaluation des compétences Angular & .NET', 45, N'Test Technique FullStack');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Categorie', N'CreatedAt', N'Description', N'DureeMinutes', N'Titre') AND [object_id] = OBJECT_ID(N'[Tests]'))
    SET IDENTITY_INSERT [Tests] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Description', N'Nom') AND [object_id] = OBJECT_ID(N'[TypesPointage]'))
    SET IDENTITY_INSERT [TypesPointage] ON;
INSERT INTO [TypesPointage] ([Id], [Actif], [Description], [Nom])
VALUES (N'tp-abs', CAST(1 AS bit), NULL, N'Absence'),
(N'tp-conge', CAST(1 AS bit), NULL, N'Congé'),
(N'tp-pres', CAST(1 AS bit), NULL, N'Présence');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Actif', N'Description', N'Nom') AND [object_id] = OBJECT_ID(N'[TypesPointage]'))
    SET IDENTITY_INSERT [TypesPointage] OFF;

UPDATE [Utilisateurs] SET [CreatedAt] = '2026-03-15T04:03:06.1369420Z', [MotDePasse] = N'$2a$11$ge5B2TeDIfNgV0athwVzbegoQH5TeMeW9TxzWsF.KTMZG0//mBY/W'
WHERE [Id] = N'user-admin';
SELECT @@ROWCOUNT;


UPDATE [Utilisateurs] SET [CreatedAt] = '2026-03-15T04:03:06.2474352Z', [MotDePasse] = N'$2a$11$5Ic61tmza2YEGFl5RWuTAOqYKlmVh.3ZgikYUufGfbXfZ9JLjCfg2'
WHERE [Id] = N'user-john';
SELECT @@ROWCOUNT;


UPDATE [Utilisateurs] SET [CreatedAt] = '2026-03-15T04:03:05.9747051Z', [MotDePasse] = N'$2a$11$mWRvLXGDlP9FEHa.9OoAAuVlzvhxEzJxt1s18zUXIVYRez610FZJS'
WHERE [Id] = N'user-superadmin';
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Enonce', N'Points', N'TestId') AND [object_id] = OBJECT_ID(N'[Questions]'))
    SET IDENTITY_INSERT [Questions] ON;
INSERT INTO [Questions] ([Id], [Enonce], [Points], [TestId])
VALUES (N'q-1', N'Qu''est-ce que l''injection de dépendances ?', 5, N'test-tech-1'),
(N'q-2', N'Différence entre Observable et Promise ?', 5, N'test-tech-1');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Enonce', N'Points', N'TestId') AND [object_id] = OBJECT_ID(N'[Questions]'))
    SET IDENTITY_INSERT [Questions] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EstCorrecte', N'QuestionId', N'Texte') AND [object_id] = OBJECT_ID(N'[Options]'))
    SET IDENTITY_INSERT [Options] ON;
INSERT INTO [Options] ([Id], [EstCorrecte], [QuestionId], [Texte])
VALUES (N'opt-1-1', CAST(1 AS bit), N'q-1', N'Un pattern de design'),
(N'opt-1-2', CAST(0 AS bit), N'q-1', N'Une base de données');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EstCorrecte', N'QuestionId', N'Texte') AND [object_id] = OBJECT_ID(N'[Options]'))
    SET IDENTITY_INSERT [Options] OFF;

CREATE INDEX [IX_Absences_UtilisateurId] ON [Absences] ([UtilisateurId]);

CREATE INDEX [IX_Conges_UtilisateurId] ON [Conges] ([UtilisateurId]);

CREATE INDEX [IX_Notifications_UtilisateurId] ON [Notifications] ([UtilisateurId]);

CREATE INDEX [IX_Options_QuestionId] ON [Options] ([QuestionId]);

CREATE INDEX [IX_Questions_TestId] ON [Questions] ([TestId]);

CREATE INDEX [IX_TestPassations_TestId] ON [TestPassations] ([TestId]);

CREATE INDEX [IX_TestPassations_UtilisateurId] ON [TestPassations] ([UtilisateurId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315040306_AddRhAndTests', N'9.0.0');

COMMIT;
GO

