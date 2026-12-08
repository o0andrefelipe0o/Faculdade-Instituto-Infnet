package org.example.models;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class Aluno {

    private final int idAluno;
    private String nome;
    private LocalDateTime dataExclusao;

    public Aluno(int idAluno, String nome) {
        this.idAluno = idAluno;
        this.nome = nome;
    }

    public int getIdAluno() {
        return idAluno;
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
        return "Aluno{" +
                "idAluno=" + idAluno +
                ", nome='" + nome + '\'' +
                ", situacao=" + (isExcluido()
                        ? "EXCLUÍDO em " + dataExclusao.format(DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm:ss"))
                        : "ATIVO") +
                '}';
    }
}
