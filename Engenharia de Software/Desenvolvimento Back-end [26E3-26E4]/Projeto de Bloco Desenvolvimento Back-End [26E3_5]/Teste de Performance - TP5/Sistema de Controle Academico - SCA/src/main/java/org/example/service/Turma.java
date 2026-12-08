package org.example.service;

import org.example.repository.Aluno;

import java.util.List;
import java.util.Optional;

public class Turma {
    private static final int MIN_ALUNOS = 2;
    private static final int MAX_ALUNOS = 5;

    private final org.example.repository.Turma turmaRepository;
    private final Aluno alunoRepository;
    private final org.example.repository.Professor professorRepository;
    private final org.example.repository.Disciplina disciplinaRepository;

    public Turma(
            org.example.repository.Turma turmaRepository,
            Aluno alunoRepository,
            org.example.repository.Professor professorRepository,
            org.example.repository.Disciplina disciplinaRepository
    ) {
        this.turmaRepository = turmaRepository;
        this.alunoRepository = alunoRepository;
        this.professorRepository = professorRepository;
        this.disciplinaRepository = disciplinaRepository;
    }

    public void cadastrar(int idTurma, String nome) {
        validarDados(idTurma, nome);

        Optional<org.example.models.Turma> existente = turmaRepository.buscarPorId(idTurma);

        if (existente.isPresent()) {
            throw new IllegalArgumentException(
                    "Já existe uma turma cadastrada com esse ID: "
                            + descrever(existente.get()) + "."
            );
        }

        org.example.models.Turma turma = new org.example.models.Turma(idTurma, nome.trim());
        turmaRepository.adicionar(turma);
    }

    public List<org.example.models.Turma> listarTodas() {
        return turmaRepository.listarTodos();
    }

    public void matricular(int idTurma, int idAluno) {
        org.example.models.Turma turma = buscarTurma(idTurma);

        org.example.models.Aluno aluno = alunoRepository.buscarPorId(idAluno)
                .orElseThrow(() ->
                        new IllegalArgumentException(
                                "Aluno com ID " + idAluno + " não encontrado."
                        )
                );

        if (aluno.isExcluido()) {
            throw new IllegalStateException(
                    "O aluno " + descrever(aluno) + " está excluído e não pode ser matriculado na turma "
                            + descrever(turma) + "."
            );
        }

        if (contarAlunosAtivos(turma) >= MAX_ALUNOS) {
            throw new IllegalStateException(
                    "A turma " + descrever(turma) + " já atingiu o limite de cinco alunos "
                            + "e não pode receber o aluno " + descrever(aluno) + "."
            );
        }

        boolean jaMatriculado = turma.getAlunos()
                .stream()
                .anyMatch(a -> a.getIdAluno() == idAluno);

        if (jaMatriculado) {
            throw new IllegalStateException(
                    "O aluno " + descrever(aluno) + " já está matriculado na turma "
                            + descrever(turma) + "."
            );
        }

        turma.matricular(aluno);
        turmaRepository.atualizar(turma);
    }

    public void alocarProfessor(int idTurma, int idProfessor) {
        org.example.models.Turma turma = buscarTurma(idTurma);

        org.example.models.Professor professor = professorRepository.buscarPorId(idProfessor)
                .orElseThrow(() ->
                        new IllegalArgumentException(
                                "Professor com ID " + idProfessor + " não encontrado."
                        )
                );

        if (professor.isExcluido()) {
            throw new IllegalStateException(
                    "O professor " + descrever(professor) + " está excluído e não pode ser alocado na turma "
                            + descrever(turma) + "."
            );
        }

        turma.alocarProfessor(professor);
        turmaRepository.atualizar(turma);
    }

    public void alocarDisciplina(int idTurma, int idDisciplina) {
        org.example.models.Turma turma = buscarTurma(idTurma);

        org.example.models.Disciplina disciplina = disciplinaRepository.buscarPorId(idDisciplina)
                .orElseThrow(() ->
                        new IllegalArgumentException(
                                "Disciplina com ID " + idDisciplina + " não encontrada."
                        )
                );

        if (disciplina.isExcluido()) {
            throw new IllegalStateException(
                    "A disciplina " + descrever(disciplina) + " está excluída e não pode ser alocada na turma "
                            + descrever(turma) + "."
            );
        }

        turma.alocarDisciplina(disciplina);
        turmaRepository.atualizar(turma);
    }

    public void abrir(int idTurma) {
        org.example.models.Turma turma = buscarTurma(idTurma);

        if (contarAlunosAtivos(turma) < MIN_ALUNOS) {
            throw new QuantidadeMinimaAlunosException(
                    "A turma " + descrever(turma) + " precisa ter pelo menos dois alunos "
                            + "para ser aberta (alunos matriculados: "
                            + contarAlunosAtivos(turma) + ")."
            );
        }

        if (turma.getProfessor() == null) {
            throw new ProfessorNaoAlocadoException(
                    "A turma " + descrever(turma) + " não pode ser aberta sem um professor alocado."
            );
        }

        if (turma.getDisciplina() == null) {
            throw new DisciplinaNaoAlocadaException(
                    "A turma " + descrever(turma) + " não pode ser aberta sem uma disciplina alocada."
            );
        }

        if (turma.getProfessor().isExcluido()) {
            throw new IllegalStateException(
                    "A turma " + descrever(turma) + " não pode ser aberta: o professor alocado "
                            + descrever(turma.getProfessor()) + " está excluído."
            );
        }

        if (turma.getDisciplina().isExcluido()) {
            throw new IllegalStateException(
                    "A turma " + descrever(turma) + " não pode ser aberta: a disciplina alocada "
                            + descrever(turma.getDisciplina()) + " está excluída."
            );
        }

        turma.abrir();
        turmaRepository.atualizar(turma);
    }

    public List<org.example.models.Aluno> exibirPauta(int idTurma) {
        return buscarTurma(idTurma).getAlunos();
    }

    public void excluir(int idTurma) {
        org.example.models.Turma turma = buscarTurma(idTurma);

        if (turma.isAberta()) {
            throw new IllegalStateException(
                    "A turma " + descrever(turma) + " já foi aberta e não pode ser excluída."
            );
        }

        turmaRepository.remover(idTurma);
    }

    private org.example.models.Turma buscarTurma(int idTurma) {
        return turmaRepository.buscarPorId(idTurma)
                .orElseThrow(() ->
                        new IllegalArgumentException(
                                "Turma com ID " + idTurma + " não encontrada."
                        )
                );
    }

    private String descrever(org.example.models.Turma turma) {
        return turma.getNome() + " (ID " + turma.getIdTurma() + ")";
    }

    private String descrever(org.example.models.Aluno aluno) {
        return aluno.getNome() + " (ID " + aluno.getIdAluno() + ")";
    }

    private String descrever(org.example.models.Professor professor) {
        return professor.getNome() + " (ID " + professor.getIdProfessor() + ")";
    }

    private String descrever(org.example.models.Disciplina disciplina) {
        return disciplina.getNome() + " (ID " + disciplina.getIdDisciplina() + ")";
    }

    // Alunos excluídos logicamente não ocupam vaga nem contam para o mínimo de alunos.
    private long contarAlunosAtivos(org.example.models.Turma turma) {
        return turma.getAlunos()
                .stream()
                .filter(aluno -> !aluno.isExcluido())
                .count();
    }

    private void validarDados(int idTurma, String nome) {
        if (idTurma <= 0) {
            throw new IllegalArgumentException(
                    "O ID da turma deve ser maior que zero."
            );
        }

        if (nome == null || nome.trim().length() <= 2) {
            throw new IllegalArgumentException(
                    "O nome da turma deve possuir mais de dois caracteres."
            );
        }
    }
}
