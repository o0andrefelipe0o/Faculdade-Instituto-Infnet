package org.example.ui;

import org.example.models.Turma;

import java.util.List;

public class Disciplina {
    private final org.example.service.Disciplina disciplinaService;

    public Disciplina(org.example.service.Disciplina disciplinaService) {
        this.disciplinaService = disciplinaService;
    }

    public void cadastrar(int idDisciplina, String nome) {
        try {
            disciplinaService.cadastrar(idDisciplina, nome);
            System.out.println("Disciplina " + nome.trim() + " (ID " + idDisciplina + ") cadastrada com sucesso.");
        } catch (RuntimeException e) {
            System.out.println("Erro ao cadastrar disciplina " + nome + " (ID " + idDisciplina + "): " + e.getMessage());
        }
    }

    public void exibirDisciplinas() {
        System.out.println("\n--- Disciplinas cadastradas ---");

        List<org.example.models.Disciplina> disciplinas = disciplinaService.listarTodos();

        for (org.example.models.Disciplina disciplina : disciplinas) {
            System.out.println(disciplina);
        }
    }

    public void excluir(int idDisciplina) {
        String disciplina = descreverDisciplina(idDisciplina);

        try {
            disciplinaService.excluir(idDisciplina);
            System.out.println("Disciplina " + disciplina + " excluída (exclusão lógica) com sucesso.");
        } catch (RuntimeException e) {
            System.out.println("Erro ao excluir disciplina " + disciplina + ": " + e.getMessage());
        }
    }

    public void exibirTurmasDaDisciplina(int idDisciplina) {
        String disciplina = descreverDisciplina(idDisciplina);

        try {
            System.out.println("\n--- Turmas da disciplina " + disciplina + " ---");

            List<Turma> turmas =
                    disciplinaService.listarTurmasDaDisciplina(idDisciplina);

            if (turmas.isEmpty()) {
                System.out.println("A disciplina " + disciplina + " não está alocada em nenhuma turma.");
                return;
            }

            for (Turma turma : turmas) {
                System.out.println(turma);
            }
        } catch (RuntimeException e) {
            System.out.println("Erro ao consultar as turmas da disciplina " + disciplina + ": " + e.getMessage());
        }
    }

    // Retorna "Nome (ID n)"; se não existir, retorna apenas "ID n".
    private String descreverDisciplina(int idDisciplina) {
        return disciplinaService.listarTodos()
                .stream()
                .filter(disciplina -> disciplina.getIdDisciplina() == idDisciplina)
                .findFirst()
                .map(disciplina -> disciplina.getNome() + " (ID " + disciplina.getIdDisciplina() + ")")
                .orElse("ID " + idDisciplina);
    }
}
