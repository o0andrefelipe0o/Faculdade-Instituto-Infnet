package org.example.models;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class Turma {

    private final int idTurma;
    private String nome;
    private final List<Aluno> alunos;
    private boolean aberta;
    private Professor professor;
    private Disciplina disciplina;

    public Turma(int idTurma, String nome) {
        this.idTurma = idTurma;
        this.nome = nome;
        this.alunos = new ArrayList<>();
        this.aberta = false;
    }

    public int getIdTurma() {
        return idTurma;
    }

    public String getNome() {
        return nome;
    }

    public void setNome(String nome) {
        this.nome = nome;
    }

    public List<Aluno> getAlunos() {
        return Collections.unmodifiableList(alunos);
    }

    public boolean isAberta() {
        return aberta;
    }

    public Professor getProfessor() {
        return professor;
    }

    public Disciplina getDisciplina() {
        return disciplina;
    }

    public void matricular(Aluno aluno) {
        alunos.add(aluno);
    }

    public void abrir() {
        aberta = true;
    }

    public void alocarProfessor(Professor professor) {
        this.professor = professor;
    }

    public void alocarDisciplina(Disciplina disciplina) {
        this.disciplina = disciplina;
    }

    @Override
    public String toString() {
        String professorTexto = professor == null
                ? "não alocado"
                : professor.getNome() + " (ID " + professor.getIdProfessor() + ")"
                + (professor.isExcluido() ? " [EXCLUÍDO]" : "");

        String disciplinaTexto = disciplina == null
                ? "não alocada"
                : disciplina.getNome() + " (ID " + disciplina.getIdDisciplina() + ")"
                + (disciplina.isExcluido() ? " [EXCLUÍDA]" : "");

        return "Turma{" +
                "idTurma=" + idTurma +
                ", nome='" + nome + '\'' +
                ", professor=" + professorTexto +
                ", disciplina=" + disciplinaTexto +
                ", quantidadeAlunos=" + alunos.size() +
                ", aberta=" + aberta +
                '}';
    }
}
