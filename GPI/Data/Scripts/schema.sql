CREATE TABLE facultad (
    id_facultad SERIAL PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE carrera (
    id_carrera SERIAL PRIMARY KEY,
    id_facultad INTEGER NOT NULL REFERENCES facultad(id_facultad),
    nombre VARCHAR(150) NOT NULL,
    duracion_anios INTEGER NOT NULL CHECK(duracion_anios > 0)
);

CREATE TABLE materia (
    id_materia SERIAL PRIMARY KEY,
    codigo VARCHAR(50) UNIQUE NOT NULL,
    nombre VARCHAR(150) NOT NULL,
    creditos INTEGER NOT NULL CHECK(creditos > 0)
);

CREATE TABLE malla (
    id_malla SERIAL PRIMARY KEY,
    id_carrera INTEGER NOT NULL REFERENCES carrera(id_carrera),
    id_materia INTEGER NOT NULL REFERENCES materia(id_materia),
    semestre INTEGER NOT NULL CHECK(semestre BETWEEN 1 AND 12),
    tipo VARCHAR(20) NOT NULL CHECK(tipo IN ('OBLIGATORIA','ELECTIVA'))
);
