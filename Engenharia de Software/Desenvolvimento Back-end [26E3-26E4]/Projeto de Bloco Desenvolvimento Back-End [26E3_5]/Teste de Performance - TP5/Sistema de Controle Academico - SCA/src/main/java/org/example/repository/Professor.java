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

public class Professor {
    private final BancoDeDados bancoDeDados;

    public Professor(BancoDeDados bancoDeDados) {
        this.bancoDeDados = bancoDeDados;
    }

    public void adicionar(org.example.models.Professor professor) {
        String sql = "INSERT INTO Professor (idProfessor, nome, dataExclusao) VALUES (?, ?, ?)";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, professor.getIdProfessor());
            ps.setString(2, professor.getNome());
            ps.setObject(3, professor.getDataExclusao(), Types.TIMESTAMP);
            ps.executeUpdate();
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao adicionar professor no banco de dados SCA.", e);
        }
    }

    public List<org.example.models.Professor> listarTodos() {
        String sql = "SELECT idProfessor, nome, dataExclusao FROM Professor ORDER BY idProfessor";
        List<org.example.models.Professor> lista = new ArrayList<>();

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql);
             ResultSet rs = ps.executeQuery()) {
            while (rs.next()) {
                lista.add(converter(rs));
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao consultar professor no banco de dados SCA.", e);
        }

        return lista;
    }

    public Optional<org.example.models.Professor> buscarPorId(int idProfessor) {
        String sql = "SELECT idProfessor, nome, dataExclusao FROM Professor WHERE idProfessor = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, idProfessor);

            try (ResultSet rs = ps.executeQuery()) {
                return rs.next() ? Optional.of(converter(rs)) : Optional.empty();
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao buscar professor no banco de dados SCA.", e);
        }
    }

    public void atualizar(org.example.models.Professor professorAtualizado) {
        String sql = "UPDATE Professor SET nome = ?, dataExclusao = ? WHERE idProfessor = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setString(1, professorAtualizado.getNome());
            ps.setObject(2, professorAtualizado.getDataExclusao(), Types.TIMESTAMP);
            ps.setInt(3, professorAtualizado.getIdProfessor());

            if (ps.executeUpdate() == 0) {
                throw new IllegalArgumentException("Professor não encontrado.");
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao atualizar professor no banco de dados SCA.", e);
        }
    }

    public void remover(int idProfessor) {
        String sql = "DELETE FROM Professor WHERE idProfessor = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, idProfessor);

            if (ps.executeUpdate() == 0) {
                throw new IllegalArgumentException("Professor não encontrado.");
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao remover professor do banco de dados SCA.", e);
        }
    }

    // Monta o objeto a partir de uma linha da tabela. dataExclusao nula = registro ativo.
    private org.example.models.Professor converter(ResultSet rs) throws SQLException {
        org.example.models.Professor professor = new org.example.models.Professor(
                rs.getInt("idProfessor"),
                rs.getString("nome")
        );
        professor.setDataExclusao(rs.getObject("dataExclusao", LocalDateTime.class));
        return professor;
    }
}
