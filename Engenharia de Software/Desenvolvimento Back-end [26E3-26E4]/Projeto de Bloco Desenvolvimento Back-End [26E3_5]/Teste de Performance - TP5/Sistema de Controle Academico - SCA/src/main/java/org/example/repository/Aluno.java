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

public class Aluno {
    private final BancoDeDados bancoDeDados;

    public Aluno(BancoDeDados bancoDeDados) {
        this.bancoDeDados = bancoDeDados;
    }

    public void adicionar(org.example.models.Aluno aluno) {
        String sql = "INSERT INTO Aluno (idAluno, nome, dataExclusao) VALUES (?, ?, ?)";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, aluno.getIdAluno());
            ps.setString(2, aluno.getNome());
            ps.setObject(3, aluno.getDataExclusao(), Types.TIMESTAMP);
            ps.executeUpdate();
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao adicionar aluno no banco de dados SCA.", e);
        }
    }

    public List<org.example.models.Aluno> listarTodos() {
        String sql = "SELECT idAluno, nome, dataExclusao FROM Aluno ORDER BY idAluno";
        List<org.example.models.Aluno> lista = new ArrayList<>();

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql);
             ResultSet rs = ps.executeQuery()) {
            while (rs.next()) {
                lista.add(converter(rs));
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao consultar aluno no banco de dados SCA.", e);
        }

        return lista;
    }

    public Optional<org.example.models.Aluno> buscarPorId(int idAluno) {
        String sql = "SELECT idAluno, nome, dataExclusao FROM Aluno WHERE idAluno = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, idAluno);

            try (ResultSet rs = ps.executeQuery()) {
                return rs.next() ? Optional.of(converter(rs)) : Optional.empty();
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao buscar aluno no banco de dados SCA.", e);
        }
    }

    public void atualizar(org.example.models.Aluno alunoAtualizado) {
        String sql = "UPDATE Aluno SET nome = ?, dataExclusao = ? WHERE idAluno = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setString(1, alunoAtualizado.getNome());
            ps.setObject(2, alunoAtualizado.getDataExclusao(), Types.TIMESTAMP);
            ps.setInt(3, alunoAtualizado.getIdAluno());

            if (ps.executeUpdate() == 0) {
                throw new IllegalArgumentException("Aluno não encontrado.");
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao atualizar aluno no banco de dados SCA.", e);
        }
    }

    public void remover(int idAluno) {
        String sql = "DELETE FROM Aluno WHERE idAluno = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, idAluno);

            if (ps.executeUpdate() == 0) {
                throw new IllegalArgumentException("Aluno não encontrado.");
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao remover aluno do banco de dados SCA.", e);
        }
    }

    // Monta o objeto a partir de uma linha da tabela. dataExclusao nula = registro ativo.
    private org.example.models.Aluno converter(ResultSet rs) throws SQLException {
        org.example.models.Aluno aluno = new org.example.models.Aluno(
                rs.getInt("idAluno"),
                rs.getString("nome")
        );
        aluno.setDataExclusao(rs.getObject("dataExclusao", LocalDateTime.class));
        return aluno;
    }
}
