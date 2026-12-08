package org.example.service;

import org.example.repository.Turma;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

public class Disciplina {
    private final org.example.repository.Disciplina disciplinaRepository;
    private final Turma turmaRepository;

    public Disciplina(
            org.example.repository.Disciplina disciplinaRepository,
            Turma turmaRepository
    ) {
        this.disciplinaRepository = disciplinaRepository;
        this.turmaRepository = turmaRepository;
    }

    public void cadastrar(int idDisciplina, String nome) {
        validarDados(idDisciplina, nome);

        if (disciplinaRepository.buscarPorId(idDisciplina).isPresent()) {
            throw new IllegalArgumentException(
                    "Já existe uma disciplina cadastrada com esse ID " + idDisciplina + "."
            );
        }

        org.example.models.Disciplina disciplina = new org.example.models.Disciplina(idDisciplina, nome.trim());
        disciplinaRepository.adicionar(disciplina);
    }

    public List<org.example.models.Disciplina> listarTodos() {
        return disciplinaRepository.listarTodos();
    }

    public void excluir(int idDisciplina) {
        org.example.models.Disciplina disciplina = disciplinaRepository.buscarPorId(idDisciplina)
                .orElseThrow(() ->
                        new IllegalArgumentException("Disciplina com ID " + idDisciplina + " não encontrada.")
                );

        if (disciplina.isExcluido()) {
            throw new IllegalStateException(
                    "A disciplina " + disciplina.getNome() + " (ID " + idDisciplina + ") já foi excluída."
            );
        }

        disciplina.setDataExclusao(LocalDateTime.now());
        disciplinaRepository.atualizar(disciplina);
    }

    public List<org.example.models.Turma> listarTurmasDaDisciplina(int idDisciplina) {
        org.example.models.Disciplina disciplina = disciplinaRepository.buscarPorId(idDisciplina)
                .orElseThrow(() ->
                        new IllegalArgumentException("Disciplina com ID " + idDisciplina + " não encontrada.")
                );

        return turmaRepository.listarTodos()
                .stream()
                .filter(turma -> turma.getDisciplina() != null
                        && turma.getDisciplina().getIdDisciplina() == disciplina.getIdDisciplina()
                )
                .collect(Collectors.toList());
    }

    private void validarDados(int idDisciplina, String nome) {
        if (idDisciplina <= 0) {
            throw new IllegalArgumentException(
                    "O ID da disciplina deve ser maior que zero."
            );
        }

        if (nome == null || nome.trim().length() <= 2) {
            throw new IllegalArgumentException(
                    "O nome da disciplina deve possuir mais de dois caracteres."
            );
        }
    }
}
