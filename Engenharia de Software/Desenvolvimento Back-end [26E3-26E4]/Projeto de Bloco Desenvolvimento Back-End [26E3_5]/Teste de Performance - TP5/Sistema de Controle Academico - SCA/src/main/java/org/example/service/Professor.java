package org.example.service;

import org.example.repository.Turma;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

public class Professor {
    private final org.example.repository.Professor professorRepository;
    private final Turma turmaRepository;

    public Professor(
            org.example.repository.Professor professorRepository,
            Turma turmaRepository
    ) {
        this.professorRepository = professorRepository;
        this.turmaRepository = turmaRepository;
    }

    public void cadastrar(int idProfessor, String nome) {
        validarDados(idProfessor, nome);

        if (professorRepository.buscarPorId(idProfessor).isPresent()) {
            throw new IllegalArgumentException(
                    "Já existe um professor cadastrado com esse ID " + idProfessor + "."
            );
        }

        org.example.models.Professor professor = new org.example.models.Professor(idProfessor, nome.trim());
        professorRepository.adicionar(professor);
    }

    public List<org.example.models.Professor> listarTodos() {
        return professorRepository.listarTodos();
    }

    public void excluir(int idProfessor) {
        org.example.models.Professor professor = professorRepository.buscarPorId(idProfessor)
                .orElseThrow(() ->
                        new IllegalArgumentException("Professor com ID " + idProfessor + " não encontrado.")
                );

        if (professor.isExcluido()) {
            throw new IllegalStateException(
                    "O professor " + professor.getNome() + " (ID " + idProfessor + ") já foi excluído."
            );
        }

        professor.setDataExclusao(LocalDateTime.now());
        professorRepository.atualizar(professor);
    }

    public List<org.example.models.Turma> listarTurmasDoProfessor(int idProfessor) {
        org.example.models.Professor professor = professorRepository.buscarPorId(idProfessor)
                .orElseThrow(() ->
                        new IllegalArgumentException("Professor com ID " + idProfessor + " não encontrado.")
                );

        return turmaRepository.listarTodos()
                .stream()
                .filter(turma -> turma.getProfessor() != null
                        && turma.getProfessor().getIdProfessor() == professor.getIdProfessor()
                )
                .collect(Collectors.toList());
    }

    private void validarDados(int idProfessor, String nome) {
        if (idProfessor <= 0) {
            throw new IllegalArgumentException(
                    "O ID do professor deve ser maior que zero."
            );
        }

        if (nome == null || nome.trim().length() <= 2) {
            throw new IllegalArgumentException(
                    "O nome do professor deve possuir mais de dois caracteres."
            );
        }
    }
}
