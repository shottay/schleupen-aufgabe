-- =============================================================================
-- Aufgabenstellung Teil 1 – Bereich Datenbanken und SQL
-- Schleupen – Bereich Energie- und Wasserwirtschaft
--
-- Datenbanksystem : PostgreSQL 18
-- Beziehungstyp   : 1:N (eine Person kann mehrere Anschriften und mehrere
--                   Telefonverbindungen besitzen)
-- Ausführung      : Über psql (z. B. verbunden mit Datenbank 'postgres'):
--                     psql -U postgres -d postgres -v ON_ERROR_STOP=1 -f Loesung_Teil_1_Datenbanken_und_SQL.sql
--                   Hinweis für GUI-Tools (z. B. pgAdmin/DBeaver):
--                   \connect ist ein psql-Befehl – dort zuerst Abschnitt 0
--                   ausführen, zur neuen Datenbank wechseln und ab Abschnitt 1
--                   fortfahren.
-- =============================================================================


-- -----------------------------------------------------------------------------
-- 0. Datenbank neu anlegen und verbinden (wiederholbar ausführbar)
-- -----------------------------------------------------------------------------
DROP DATABASE IF EXISTS schleupen_personenverwaltung WITH (FORCE);
CREATE DATABASE schleupen_personenverwaltung ENCODING 'UTF8';
\connect schleupen_personenverwaltung

-- Sicherstellen, dass Umlaute und 'ß' aus der UTF-8-Datei korrekt gelesen werden
SET client_encoding = 'UTF8';

DROP VIEW IF EXISTS vw_PersonenUebersicht;
DROP TABLE IF EXISTS Telefonverbindung;
DROP TABLE IF EXISTS Anschrift;
DROP TABLE IF EXISTS Person;


-- -----------------------------------------------------------------------------
-- 1. Datenmodell & Tabellenerstellung
-- -----------------------------------------------------------------------------

-- Entität: Person
CREATE TABLE Person (
    PersonId     INT          GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    Name         VARCHAR(100) NOT NULL,  -- Nachname
    Vorname      VARCHAR(100) NOT NULL,
    Geburtsdatum DATE         NOT NULL
);

-- Entität: Anschrift (1:N zu Person)
-- VARCHAR für Postleitzahl (führende Nullen, z. B. '01067') und Hausnummer (z. B. '12a')
CREATE TABLE Anschrift (
    AnschriftId  INT          GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    PersonId     INT          NOT NULL,
    Postleitzahl VARCHAR(10)  NOT NULL,
    Ort          VARCHAR(100) NOT NULL,
    Strasse      VARCHAR(150) NOT NULL,
    Hausnummer   VARCHAR(20)  NOT NULL,
    CONSTRAINT fk_anschrift_person
        FOREIGN KEY (PersonId)
        REFERENCES Person (PersonId)
        ON DELETE RESTRICT  -- Löschen einer Person ablehnen, solange Anschriften existieren
);

-- Entität: Telefonverbindung (1:N zu Person)
-- VARCHAR für Nummer (führende '0', '+' sowie Formatierungszeichen bleiben erhalten)
CREATE TABLE Telefonverbindung (
    TelefonverbindungId INT         GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    PersonId            INT         NOT NULL,
    Nummer              VARCHAR(30) NOT NULL,
    CONSTRAINT fk_telefonverbindung_person
        FOREIGN KEY (PersonId)
        REFERENCES Person (PersonId)
        ON DELETE RESTRICT  -- Löschen einer Person ablehnen, solange Telefonnummern existieren
);

-- Indizes auf Fremdschlüssel und häufig abgefragte Spalten
CREATE INDEX idx_anschrift_personid         ON Anschrift (PersonId);
CREATE INDEX idx_anschrift_ort              ON Anschrift (Ort);
CREATE INDEX idx_telefonverbindung_personid ON Telefonverbindung (PersonId);


-- -----------------------------------------------------------------------------
-- 2. Befüllen mit repräsentativen Musterdaten
-- -----------------------------------------------------------------------------

-- 7 Personen (decken Mehrfachadressen, Mehrfachnummern, fehlende Adresse/Telefon
-- sowie deutsche Umlaute ä/ö/ü und 'ß' für den UPPER()-Test ab)
INSERT INTO Person (Name, Vorname, Geburtsdatum) VALUES
    ('Mustermann', 'Max',    '1985-04-12'),  -- PersonId 1: 2x Dresden, 2 gültige Nummern
    ('Müller',     'Bärbel', '1990-09-23'),  -- PersonId 2: 1x Dresden, 3 Nummern (1 ungültig)
    ('Weber',      'Lukas',  '1978-01-15'),  -- PersonId 3: Leipzig + Dresden, 1 gültige Nummer
    ('Becker',     'Sophie', '1995-11-30'),  -- PersonId 4: Berlin, 2 Nummern (1 ungültig)
    ('Weiß',       'Jürgen', '1982-06-07'),  -- PersonId 5: Leipzig, 1 ungültige Nummer
    ('Hoffmann',   'Clara',  '2000-02-19'),  -- PersonId 6: München, keine Telefonnummer
    ('Schröder',   'Tim',    '1988-08-03');  -- PersonId 7: keine Anschrift, 2 gültige Nummern

-- Anschriften (Person 1 hat 2 Adressen in Dresden; Person 3 hat Leipzig + Dresden; Person 7 hat keine)
INSERT INTO Anschrift (PersonId, Postleitzahl, Ort, Strasse, Hausnummer) VALUES
    (1, '01067', 'Dresden', 'Prager Straße',      '10'),
    (1, '01097', 'Dresden', 'Hauptstraße',        '22a'),
    (2, '01307', 'Dresden', 'Blasewitzer Straße', '45'),
    (3, '04109', 'Leipzig', 'Grimmaische Straße', '8'),
    (3, '01069', 'Dresden', 'Wiener Straße',      '14'),
    (4, '10115', 'Berlin',  'Friedrichstraße',    '120'),
    (5, '04229', 'Leipzig', 'Karl-Heine-Straße',  '33b'),
    (6, '80331', 'München', 'Marienplatz',        '5');

-- Telefonverbindungen (inkl. 3 Nummern, die nicht mit '0' oder '+' beginnen, für den Löschtest)
INSERT INTO Telefonverbindung (PersonId, Nummer) VALUES
    (1, '0351 123456'),
    (1, '+49 170 1112223'),
    (2, '0351 654321'),
    (2, '+49 351 777888'),
    (2, '351999888'),        -- beginnt nicht mit '0' oder '+' (wird später gelöscht)
    (3, '+49 341 555666'),
    (4, '030 987654'),
    (4, '4930111222'),       -- beginnt nicht mit '0' oder '+' (wird später gelöscht)
    (5, '1234567'),          -- beginnt nicht mit '0' oder '+' (wird später gelöscht)
    (7, '0171 5554443'),
    (7, '+49 171 5554444');


-- -----------------------------------------------------------------------------
-- 3. Live-Demonstration der referentiellen Integrität (Löschsperre)
-- -----------------------------------------------------------------------------
-- Versuch, eine Person mit vorhandenen Anschriften/Telefonnummern zu löschen.
-- Der Datenbankserver lehnt dies mit foreign_key_violation ab; der Block fängt
-- den Fehler ab, damit das Skript sauber weiterläuft.
DO $$
BEGIN
    DELETE FROM Person WHERE PersonId = 1;
    RAISE EXCEPTION 'FEHLER: Löschen hätte durch referentielle Integrität verhindert werden müssen!';
EXCEPTION
    WHEN restrict_violation OR foreign_key_violation THEN
        RAISE NOTICE 'Referentielle Integrität bestätigt: Löschen von PersonId = 1 wurde abgelehnt (%).', SQLERRM;
END $$;


-- -----------------------------------------------------------------------------
-- 4. Abfragen & Auswertungen
-- -----------------------------------------------------------------------------

-- 4.1 Wie viele Personendatensätze sind vorhanden?
SELECT
    COUNT(*) AS AnzahlPersonen
FROM Person;

-- 4.2 Wie viele Personen wohnen in Dresden?
-- DISTINCT stellt sicher, dass Personen mit mehreren Dresdner Anschriften nur 1x zählen.
SELECT
    COUNT(DISTINCT PersonId) AS AnzahlPersonenInDresden
FROM Anschrift
WHERE Ort = 'Dresden';

-- 4.3 Wie viele Personen haben mehr als eine Telefonnummer?
SELECT
    COUNT(*) AS AnzahlPersonenMitMehrerenTelefonnummern
FROM (
    SELECT PersonId
    FROM Telefonverbindung
    GROUP BY PersonId
    HAVING COUNT(*) > 1
) AS PersonenMitMehrerenNummern;

-- 4.4 Anzahl der Personen pro Ort (nur vorhandene Orte, Personen je Ort eindeutig gezählt)
SELECT
    Ort,
    COUNT(DISTINCT PersonId) AS AnzahlPersonen
FROM Anschrift
GROUP BY Ort
ORDER BY AnzahlPersonen DESC, Ort ASC;


-- -----------------------------------------------------------------------------
-- 5. View: Alle Personen mit ihren Anschriften und Telefonnummern
-- -----------------------------------------------------------------------------
-- LEFT JOIN stellt sicher, dass alle Personen enthalten sind – auch ohne
-- Anschrift (z. B. Tim Schröder) oder ohne Telefonnummer (z. B. Clara Hoffmann).
CREATE OR REPLACE VIEW vw_PersonenUebersicht AS
SELECT
    p.PersonId,
    p.Vorname,
    p.Name,
    p.Geburtsdatum,
    a.AnschriftId,
    a.Postleitzahl,
    a.Ort,
    a.Strasse,
    a.Hausnummer,
    t.TelefonverbindungId,
    t.Nummer AS Telefonnummer
FROM Person p
LEFT JOIN Anschrift a         ON a.PersonId = p.PersonId
LEFT JOIN Telefonverbindung t ON t.PersonId = p.PersonId;

-- Testabfrage auf die View
SELECT *
FROM vw_PersonenUebersicht
ORDER BY PersonId, AnschriftId, TelefonverbindungId;


-- -----------------------------------------------------------------------------
-- 6. Löschbefehl: Alle Telefonnummern löschen, die nicht mit '0' oder '+' beginnen
-- -----------------------------------------------------------------------------
DELETE FROM Telefonverbindung
WHERE Nummer NOT LIKE '0%'
  AND Nummer NOT LIKE '+%';

-- Kontrolle der verbleibenden Telefonverbindungen
SELECT *
FROM Telefonverbindung
ORDER BY PersonId, TelefonverbindungId;


-- -----------------------------------------------------------------------------
-- 7. Tabelle Person um Spalte für den Namen in Großschreibung erweitern
-- -----------------------------------------------------------------------------
ALTER TABLE Person
    ADD COLUMN NameGross VARCHAR(201);


-- -----------------------------------------------------------------------------
-- 8. Neue Spalte mit Vor- und Nachname komplett in Großbuchstaben befüllen
-- -----------------------------------------------------------------------------
UPDATE Person
SET NameGross = UPPER(Vorname || ' ' || Name);

-- Abschließende Kontrolle der Tabelle Person
SELECT
    PersonId,
    Vorname,
    Name,
    Geburtsdatum,
    NameGross
FROM Person
ORDER BY PersonId;
