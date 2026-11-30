CREATE TABLE [dbo].[Utenti] (
    [id]       INT           IDENTITY (1, 1) NOT NULL,
    [email]    VARCHAR (100) NOT NULL,
    [username] VARCHAR (50)  NOT NULL,
    [password] VARCHAR (100) NOT NULL,
    [admin]    INT           DEFAULT ((0)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([username] ASC),
    UNIQUE NONCLUSTERED ([email] ASC)
);

CREATE TABLE [dbo].[Prenotazioni] (
    [id]           INT  IDENTITY (1, 1) NOT NULL,
    [cod_utente]   INT  NOT NULL,
    [dataIngresso] DATE NOT NULL,
    [dataUscita]   DATE NOT NULL,
    [postiLetto]   INT  NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    FOREIGN KEY ([cod_utente]) REFERENCES [dbo].[Utenti] ([id])
);
