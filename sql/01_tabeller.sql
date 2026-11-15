

PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS bokning;
DROP TABLE IF EXISTS kund;
DROP TABLE IF EXISTS rum;
DROP TABLE IF EXISTS boende;
DROP TABLE IF EXISTS ort;


CREATE TABLE ort (
    id INTEGER PRIMARY KEY,
    namn TEXT NOT NULL UNIQUE
);

CREATE TABLE boende (
    id INTEGER PRIMARY KEY,
    namn TEXT NOT NULL,
    ort_id INTEGER NOT NULL REFERENCES ort(id),
    pool INTEGER NOT NULL CHECK (pool IN (0, 1)),
    restaurang INTEGER NOT NULL CHECK (restaurang IN (0, 1)),
    avstand_strand INTEGER NOT NULL CHECK (avstand_strand >= 0),
    avstand_centrum INTEGER NOT NULL CHECK (avstand_centrum >= 0),
    omdome INTEGER NOT NULL CHECK (omdome BETWEEN 1 AND 5),
    UNIQUE (namn, ort_id)
);

CREATE TABLE rum (
    id INTEGER PRIMARY KEY,
    boende_id INTEGER NOT NULL REFERENCES boende(id),
    rumsnummer TEXT NOT NULL,
    max_personer INTEGER NOT NULL CHECK (max_personer > 0),
    pris_per_natt INTEGER NOT NULL CHECK (pris_per_natt > 0), 
    UNIQUE (boende_id, rumsnummer)  
);

CREATE TABLE kund (
    id INTEGER PRIMARY KEY,
    fornamn TEXT NOT NULL,
    efternamn TEXT NOT NULL,
    telefon TEXT NOT NULL,
    epost TEXT NOT NULL UNIQUE
);


CREATE TABLE bokning (
    id INTEGER PRIMARY KEY,
    kund_id INTEGER NOT NULL REFERENCES kund(id),
    rum_id INTEGER NOT NULL REFERENCES rum(id),
    incheckning TEXT NOT NULL,  
    utcheckning TEXT NOT NULL,  
    antal_personer INTEGER NOT NULL CHECK (antal_personer > 0),
    CHECK (utcheckning > incheckning),
    CHECK (incheckning >= '2026-12-01' AND utcheckning <= '2027-01-01')
);
