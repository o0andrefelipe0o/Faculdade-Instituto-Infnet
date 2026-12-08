package org.example.repository;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Types;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

public class Turma {
    private final BancoDeDados bancoDeDados;

    public Turma(BancoDeDados bancoDeDados) {
        this.bancoDeDados = bancoDeDados;
    }

    public void adicionar(org.example.models.Turma turma) {
        String sql = "INSERT INTO Turma (idTurma, nome, aberta, idProfessor, idDisciplina) VALUES (?, ?, ?, ?, ?)";

        try (Connection conexao = bancoDeDados.abrirConexao()) {
            conexao.setAutoCommit(false);

            try (PreparedStatement ps = conexao.prepareStatement(sql)) {
                ps.setInt(1, turma.getIdTurma());
                ps.setString(2, turma.getNome());
                ps.setBoolean(3, turma.isAberta());
                ps.setObject(4, turma.getProfessor() == null ? null : turma.getProfessor().getIdProfessor(), Types.INTEGER);
                ps.setObject(5, turma.getDisciplina() == null ? null : turma.getDisciplina().getIdDisciplina(), Types.INTEGER);
                ps.executeUpdate();

                gravarMatriculas(conexao, turma);
                conexao.commit();
            } catch (SQLException | RuntimeException e) {
                conexao.rollback();
                throw e;
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao adicionar turma no banco de dados SCA.", e);
        }
    }

    public List<org.example.models.Turma> listarTodos() {
        return consultar("", null);
    }

    public Optional<org.example.models.Turma> buscarPorId(int idTurma) {
        return consultar("WHERE t.idTurma = ?", idTurma).stream().findFirst();
    }

    public void atualizar(org.example.models.Turma turmaAtualizada) {
        String sql = "UPDATE Turma SET nome = ?, aberta = ?, idProfessor = ?, idDisciplina = ? WHERE idTurma = ?";

        try (Connection conexao = bancoDeDados.abrirConexao()) {
            conexao.setAutoCommit(false);

            try (PreparedStatement ps = conexao.prepareStatement(sql)) {
                ps.setString(1, turmaAtualizada.getNome());
                ps.setBoolean(2, turmaAtualizada.isAberta());
                ps.setObject(3, turmaAtualizada.getProfessor() == null ? null : turmaAtualizada.getProfessor().getIdProfessor(), Types.INTEGER);
                ps.setObject(4, turmaAtualizada.getDisciplina() == null ? null : turmaAtualizada.getDisciplina().getIdDisciplina(), Types.INTEGER);
                ps.setInt(5, turmaAtualizada.getIdTurma());

                if (ps.executeUpdate() == 0) {
                    throw new IllegalArgumentException("Turma não encontrada.");
                }

                apagarMatriculas(conexao, turmaAtualizada.getIdTurma());
                gravarMatriculas(conexao, turmaAtualizada);
                conexao.commit();
            } catch (SQLException | RuntimeException e) {
                conexao.rollback();
                throw e;
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao atualizar turma no banco de dados SCA.", e);
        }
    }

    public void remover(int idTurma) {
        String sql = "DELETE FROM Turma WHERE idTurma = ?";

        try (Connection conexao = bancoDeDados.abrirConexao()) {
            conexao.setAutoCommit(false);

            try (PreparedStatement ps = conexao.prepareStatement(sql)) {
                apagarMatriculas(conexao, idTurma);

                ps.setInt(1, idTurma);

                if (ps.executeUpdate() == 0) {
                    throw new IllegalArgumentException("Turma não encontrada.");
                }

                conexao.commit();
            } catch (SQLException | RuntimeException e) {
                conexao.rollback();
                throw e;
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao remover turma do banco de dados SCA.", e);
        }
    }

    // Busca as turmas (todas, ou só a do filtro) já com professor, disciplina e alunos matriculados.
    private List<org.example.models.Turma> consultar(String filtro, Integer parametro) {
        String sql = "SELECT t.idTurma, t.nome, t.aberta, "
                + "p.idProfessor, p.nome AS nomeProfessor, p.dataExclusao AS exclusaoProfessor, "
                + "d.idDisciplina, d.nome AS nomeDisciplina, d.dataExclusao AS exclusaoDisciplina "
                + "FROM Turma t "
                + "LEFT JOIN Professor p ON p.idProfessor = t.idProfessor "
                + "LEFT JOIN Disciplina d ON d.idDisciplina = t.idDisciplina "
                + filtro + " ORDER BY t.idTurma";

        List<org.example.models.Turma> turmas = new ArrayList<>();

        try (Connection conexao = bancoDeDados.abrirConexao()) {
            try (PreparedStatement ps = conexao.prepareStatement(sql)) {
                if (parametro != null) {
                    ps.setInt(1, parametro);
                }

                try (ResultSet rs = ps.executeQuery()) {
                    while (rs.next()) {
                        turmas.add(converter(rs));
                    }
                }
            }

            for (org.example.models.Turma turma : turmas) {
                carregarAlunos(conexao, turma);
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao consultar turmas no banco de dados SCA.", e);
        }

        return turmas;
    }

    // Monta a turma a partir de uma linha da consulta; as colunas do professor e da disciplina são nulas se não alocados.
    private org.example.models.Turma converter(ResultSet rs) throws SQLException {
        org.example.models.Turma turma = new org.example.models.Turma(
                rs.getInt("idTurma"),
                rs.getString("nome")
        );

        if (rs.getBoolean("aberta")) {
            turma.abrir();
        }

        int idProfessor = rs.getInt("idProfessor");

        if (!rs.wasNull()) {
            org.example.models.Professor professor =
                    new org.example.models.Professor(idProfessor, rs.getString("nomeProfessor"));
            professor.setDataExclusao(rs.getObject("exclusaoProfessor", LocalDateTime.class));
            turma.alocarProfessor(professor);
        }

        int idDisciplina = rs.getInt("idDisciplina");

        if (!rs.wasNull()) {
            org.example.models.Disciplina disciplina =
                    new org.example.models.Disciplina(idDisciplina, rs.getString("nomeDisciplina"));
            disciplina.setDataExclusao(rs.getObject("exclusaoDisciplina", LocalDateTime.class));
            turma.alocarDisciplina(disciplina);
        }

        return turma;
    }

    private void carregarAlunos(Connection conexao, org.example.models.Turma turma) throws SQLException {
        String sql = "SELECT a.idAluno, a.nome, a.dataExclusao "
                + "FROM Matricula m JOIN Aluno a ON a.idAluno = m.idAluno "
                + "WHERE m.idTurma = ? ORDER BY a.nome, a.idAluno";

        try (PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, turma.getIdTurma());

            try (ResultSet rs = ps.executeQuery()) {
                while (rs.next()) {
                    org.example.models.Aluno aluno =
                            new org.example.models.Aluno(rs.getInt("idAluno"), rs.getString("nome"));
                    aluno.setDataExclusao(rs.getObject("dataExclusao", LocalDateTime.class));
                    turma.matricular(aluno);
                }
            }
        }
    }

    private void apagarMatriculas(Connection conexao, int idTurma) throws SQLException {
        try (PreparedStatement ps = conexao.prepareStatement("DELETE FROM Matricula WHERE idTurma = ?")) {
            ps.setInt(1, idTurma);
            ps.executeUpdate();
        }
    }

    private void gravarMatriculas(Connection conexao, org.example.models.Turma turma) throws SQLException {
        try (PreparedStatement ps = conexao.prepareStatement("INSERT INTO Matricula (idTurma, idAluno) VALUES (?, ?)")) {
            for (org.example.models.Aluno aluno : turma.getAlunos()) {
                ps.setInt(1, turma.getIdTurma());
                ps.setInt(2, aluno.getIdAluno());
                ps.executeUpdate();
            }
        }
    }
}
