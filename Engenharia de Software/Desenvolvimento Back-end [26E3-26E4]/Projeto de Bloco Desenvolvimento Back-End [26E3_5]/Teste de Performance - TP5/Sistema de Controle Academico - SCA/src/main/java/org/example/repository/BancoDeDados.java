package org.example.repository;

import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.SQLException;
import java.sql.Statement;
import java.util.List;

public class BancoDeDados {
    private final String url;

    public BancoDeDados(String url) {
        this.url = url;
    }

    public Connection abrirConexao() {
        try {
            return DriverManager.getConnection(url);
        } catch (SQLException e) {
            throw new IllegalStateException("Não foi possível conectar ao banco de dados SCA.", e);
        }
    }

    // Apaga e recria as tabelas do banco SCA, para que cada execução comece com o banco vazio.
    public void recriarTabelas() {
        List<String> comandos = List.of(
                "DROP TABLE IF EXISTS Matricula",
                "DROP TABLE IF EXISTS Turma",
                "DROP TABLE IF EXISTS Disciplina",
                "DROP TABLE IF EXISTS Professor",
                "DROP TABLE IF EXISTS Aluno",

                "CREATE TABLE Aluno (" +
                        "idAluno INTEGER NOT NULL PRIMARY KEY, " +
                        "nome VARCHAR(100) NOT NULL, " +
                        "dataExclusao TIMESTAMP)",

                "CREATE TABLE Professor (" +
                        "idProfessor INTEGER NOT NULL PRIMARY KEY, " +
                        "nome VARCHAR(100) NOT NULL, " +
                        "dataExclusao TIMESTAMP)",

                "CREATE TABLE Disciplina (" +
                        "idDisciplina INTEGER NOT NULL PRIMARY KEY, " +
                        "nome VARCHAR(100) NOT NULL, " +
                        "dataExclusao TIMESTAMP)",

                "CREATE TABLE Turma (" +
                        "idTurma INTEGER NOT NULL PRIMARY KEY, " +
                        "nome VARCHAR(100) NOT NULL, " +
                        "aberta BOOLEAN NOT NULL, " +
                        "idProfessor INTEGER, " +
                        "idDisciplina INTEGER, " +
                        "FOREIGN KEY (idProfessor) REFERENCES Professor (idProfessor), " +
                        "FOREIGN KEY (idDisciplina) REFERENCES Disciplina (idDisciplina))",

                "CREATE TABLE Matricula (" +
                        "idTurma INTEGER NOT NULL, " +
                        "idAluno INTEGER NOT NULL, " +
                        "PRIMARY KEY (idTurma, idAluno), " +
                        "FOREIGN KEY (idTurma) REFERENCES Turma (idTurma), " +
                        "FOREIGN KEY (idAluno) REFERENCES Aluno (idAluno))"
        );

        try (Connection conexao = abrirConexao(); Statement st = conexao.createStatement()) {
            for (String sql : comandos) {
                st.execute(sql);
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao criar as tabelas do banco de dados SCA.", e);
        }
    }
}
