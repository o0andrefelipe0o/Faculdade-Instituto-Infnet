package org.example.ui;

import org.example.models.Turma;

import java.util.List;

public class Professor {
    private final org.example.service.Professor professorService;

    public Professor(org.example.service.Professor professorService) {
        this.professorService = professorService;
    }

    public void cadastrar(int idProfessor, String nome) {
        try {
            professorService.cadastrar(idProfessor, nome);
            System.out.println("Professor " + nome.trim() + " (ID " + idProfessor + ") cadastrado com sucesso.");
        } catch (RuntimeException e) {
            System.out.println("Erro ao cadastrar professor " + nome + " (ID " + idProfessor + "): " + e.getMessage());
        }
    }

    public void exibirProfessores() {
        System.out.println("\n--- Professores cadastrados ---");

        List<org.example.models.Professor> professores = professorService.listarTodos();

        for (org.example.models.Professor professor : professores) {
            System.out.println(professor);
        }
    }

    public void excluir(int idProfessor) {
        String professor = descreverProfessor(idProfessor);

        try {
            professorService.excluir(idProfessor);
            System.out.println("Professor " + professor + " excluído (exclusão lógica) com sucesso.");
        } catch (RuntimeException e) {
            System.out.println("Erro ao excluir professor " + professor + ": " + e.getMessage());
        }
    }

    public void exibirTurmasDoProfessor(int idProfessor) {
        String professor = descreverProfessor(idProfessor);

        try {
            System.out.println("\n--- Turmas do professor " + professor + " ---");

            List<Turma> turmas =
                    professorService.listarTurmasDoProfessor(idProfessor);

            if (turmas.isEmpty()) {
                System.out.println("O professor " + professor + " não está alocado em nenhuma turma.");
                return;
            }

            for (Turma turma : turmas) {
                System.out.println(turma);
            }
        } catch (RuntimeException e) {
            System.out.println("Erro ao consultar as turmas do professor " + professor + ": " + e.getMessage());
        }
    }

    // Retorna "Nome (ID n)"; se não existir, retorna apenas "ID n".
    private String descreverProfessor(int idProfessor) {
        return professorService.listarTodos()
                .stream()
                .filter(professor -> professor.getIdProfessor() == idProfessor)
                .findFirst()
                .map(professor -> professor.getNome() + " (ID " + professor.getIdProfessor() + ")")
                .orElse("ID " + idProfessor);
    }
}
