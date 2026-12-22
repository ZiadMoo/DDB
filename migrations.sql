CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE TABLE "Events" (
        "Id" uuid NOT NULL,
        "Name" character varying(200) NOT NULL,
        "Location" character varying(300) NOT NULL,
        "EventDate" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_Events" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE TABLE "Users" (
        "Id" uuid NOT NULL,
        "Name" character varying(200) NOT NULL,
        "Email" character varying(320) NOT NULL,
        CONSTRAINT "PK_Users" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE TABLE "TicketInventories" (
        "EventId" uuid NOT NULL,
        "TotalQuantity" integer NOT NULL,
        "ReservedQuantity" integer NOT NULL,
        "SoldQuantity" integer NOT NULL,
        CONSTRAINT "PK_TicketInventories" PRIMARY KEY ("EventId"),
        CONSTRAINT "FK_TicketInventories_Events_EventId" FOREIGN KEY ("EventId") REFERENCES "Events" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE TABLE "Reservations" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "EventId" uuid NOT NULL,
        "Quantity" integer NOT NULL,
        "Status" character varying(50) NOT NULL,
        "IdempotencyKey" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_Reservations" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Reservations_Events_EventId" FOREIGN KEY ("EventId") REFERENCES "Events" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_Reservations_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE INDEX "IX_Reservations_EventId" ON "Reservations" ("EventId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Reservations_IdempotencyKey" ON "Reservations" ("IdempotencyKey");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE INDEX "IX_Reservations_UserId" ON "Reservations" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Users_Email" ON "Users" ("Email");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261213181825_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261213181825_InitialCreate', '9.0.1');
    END IF;
END $EF$;
COMMIT;

