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

public class Disciplina {
    private final BancoDeDados bancoDeDados;

    public Disciplina(BancoDeDados bancoDeDados) {
        this.bancoDeDados = bancoDeDados;
    }

    public void adicionar(org.example.models.Disciplina disciplina) {
        String sql = "INSERT INTO Disciplina (idDisciplina, nome, dataExclusao) VALUES (?, ?, ?)";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, disciplina.getIdDisciplina());
            ps.setString(2, disciplina.getNome());
            ps.setObject(3, disciplina.getDataExclusao(), Types.TIMESTAMP);
            ps.executeUpdate();
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao adicionar disciplina no banco de dados SCA.", e);
        }
    }

    public List<org.example.models.Disciplina> listarTodos() {
        String sql = "SELECT idDisciplina, nome, dataExclusao FROM Disciplina ORDER BY idDisciplina";
        List<org.example.models.Disciplina> lista = new ArrayList<>();

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql);
             ResultSet rs = ps.executeQuery()) {
            while (rs.next()) {
                lista.add(converter(rs));
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao consultar disciplina no banco de dados SCA.", e);
        }

        return lista;
    }

    public Optional<org.example.models.Disciplina> buscarPorId(int idDisciplina) {
        String sql = "SELECT idDisciplina, nome, dataExclusao FROM Disciplina WHERE idDisciplina = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, idDisciplina);

            try (ResultSet rs = ps.executeQuery()) {
                return rs.next() ? Optional.of(converter(rs)) : Optional.empty();
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao buscar disciplina no banco de dados SCA.", e);
        }
    }

    public void atualizar(org.example.models.Disciplina disciplinaAtualizado) {
        String sql = "UPDATE Disciplina SET nome = ?, dataExclusao = ? WHERE idDisciplina = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setString(1, disciplinaAtualizado.getNome());
            ps.setObject(2, disciplinaAtualizado.getDataExclusao(), Types.TIMESTAMP);
            ps.setInt(3, disciplinaAtualizado.getIdDisciplina());

            if (ps.executeUpdate() == 0) {
                throw new IllegalArgumentException("Disciplina não encontrada.");
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao atualizar disciplina no banco de dados SCA.", e);
        }
    }

    public void remover(int idDisciplina) {
        String sql = "DELETE FROM Disciplina WHERE idDisciplina = ?";

        try (Connection conexao = bancoDeDados.abrirConexao();
             PreparedStatement ps = conexao.prepareStatement(sql)) {
            ps.setInt(1, idDisciplina);

            if (ps.executeUpdate() == 0) {
                throw new IllegalArgumentException("Disciplina não encontrada.");
            }
        } catch (SQLException e) {
            throw new IllegalStateException("Erro ao remover disciplina do banco de dados SCA.", e);
        }
    }

    // Monta o objeto a partir de uma linha da tabela. dataExclusao nula = registro ativo.
    private org.example.models.Disciplina converter(ResultSet rs) throws SQLException {
        org.example.models.Disciplina disciplina = new org.example.models.Disciplina(
                rs.getInt("idDisciplina"),
                rs.getString("nome")
        );
        disciplina.setDataExclusao(rs.getObject("dataExclusao", LocalDateTime.class));
        return disciplina;
    }
}
