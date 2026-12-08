package org.example.models;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class Professor {

    private final int idProfessor;
    private String nome;
    private LocalDateTime dataExclusao;

    public Professor(int idProfessor, String nome) {
        this.idProfessor = idProfessor;
        this.nome = nome;
    }

    public int getIdProfessor() {
        return idProfessor;
    }

    public String getNome() {
        return nome;
    }

    public void setNome(String nome) {
        this.nome = nome;
    }

    public LocalDateTime getDataExclusao() {
        return dataExclusao;
    }

    public void setDataExclusao(LocalDateTime dataExclusao) {
        this.dataExclusao = dataExclusao;
    }

    public boolean isExcluido() {
        return dataExclusao != null;
    }

    @Override
    public String toString() {
        return "Professor{" +
                "idProfessor=" + idProfessor +
                ", nome='" + nome + '\'' +
                ", situacao=" + (isExcluido()
                        ? "EXCLUÍDO em " + dataExclusao.format(DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm:ss"))
                        : "ATIVO") +
                '}';
    }
}
