package org.example.models;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class Disciplina {

    private final int idDisciplina;
    private String nome;
    private LocalDateTime dataExclusao;

    public Disciplina(int idDisciplina, String nome) {
        this.idDisciplina = idDisciplina;
        this.nome = nome;
    }

    public int getIdDisciplina() {
        return idDisciplina;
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
        return "Disciplina{" +
                "idDisciplina=" + idDisciplina +
                ", nome='" + nome + '\'' +
                ", situacao=" + (isExcluido()
                        ? "EXCLUÍDO em " + dataExclusao.format(DateTimeFormatter.ofPattern("dd/MM/yyyy HH:mm:ss"))
                        : "ATIVO") +
                '}';
    }
}
