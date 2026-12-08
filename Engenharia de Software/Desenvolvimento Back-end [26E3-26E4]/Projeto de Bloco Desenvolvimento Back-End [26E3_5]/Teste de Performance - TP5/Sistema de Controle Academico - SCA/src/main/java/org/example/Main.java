package org.example;

import org.example.repository.BancoDeDados;

public class Main {
    public static void main(String[] args) {

        // Banco de dados SCA (H2 em arquivo) e criação das tabelas vazias a cada execução
        BancoDeDados bancoDeDados = new BancoDeDados("jdbc:h2:./sca");
        bancoDeDados.recriarTabelas();

        // Repositories: injeção do banco de dados
        org.example.repository.Aluno alunoRepository = new org.example.repository.Aluno(bancoDeDados);
        org.example.repository.Professor professorRepository = new org.example.repository.Professor(bancoDeDados);
        org.example.repository.Disciplina disciplinaRepository = new org.example.repository.Disciplina(bancoDeDados);
        org.example.repository.Turma turmaRepository = new org.example.repository.Turma(bancoDeDados);

        // Services: injeção das dependências
        org.example.service.Aluno alunoService = new org.example.service.Aluno(
                alunoRepository,
                turmaRepository
        );

        org.example.service.Professor professorService = new org.example.service.Professor(
                professorRepository,
                turmaRepository
        );

        org.example.service.Disciplina disciplinaService = new org.example.service.Disciplina(
                disciplinaRepository,
                turmaRepository
        );

        org.example.service.Turma turmaService = new org.example.service.Turma(
                turmaRepository,
                alunoRepository,
                professorRepository,
                disciplinaRepository
        );

        // UI: injeção dos Services
        org.example.ui.Aluno alunoUI = new org.example.ui.Aluno(alunoService);
        org.example.ui.Professor professorUI = new org.example.ui.Professor(professorService);
        org.example.ui.Disciplina disciplinaUI = new org.example.ui.Disciplina(disciplinaService);
        org.example.ui.Turma turmaUI = new org.example.ui.Turma(turmaService);

        // Cadastro de alunos
        System.out.println("========== CADASTRO DE ALUNOS ==========");
        alunoUI.cadastrar(1, "André Felipe");
        alunoUI.cadastrar(2, "Bruno Silva");
        alunoUI.cadastrar(3, "Carlos Souza");
        alunoUI.cadastrar(4, "Daniel Oliveira");
        alunoUI.cadastrar(5, "Eduardo Santos");
        alunoUI.cadastrar(6, "Felipe Costa");
        alunoUI.cadastrar(7, "Gabriel Rocha");
        alunoUI.cadastrar(0, "Henrique Lima");  // ID inválido
        alunoUI.cadastrar(8, "Al");             // nome com dois caracteres
        alunoUI.cadastrar(1, "Igor Mendes");    // ID repetido

        // Cadastro de professores
        System.out.println("\n========== CADASTRO DE PROFESSORES ==========");
        professorUI.cadastrar(1, "Ricardo Lima");
        professorUI.cadastrar(2, "Helena Martins");
        professorUI.cadastrar(3, "Otávio Ramos");

        // Cadastro de disciplinas
        System.out.println("\n========== CADASTRO DE DISCIPLINAS ==========");
        disciplinaUI.cadastrar(1, "Programação Orientada a Objetos");
        disciplinaUI.cadastrar(2, "Banco de Dados");
        disciplinaUI.cadastrar(3, "Engenharia de Software");

        // Cadastro de turmas
        System.out.println("\n========== CADASTRO DE TURMAS ==========");
        turmaUI.cadastrar(101, "Programação Java");
        turmaUI.cadastrar(102, "Banco de Dados");
        turmaUI.cadastrar(103, "Engenharia de Software");
        turmaUI.cadastrar(104, "Redes de Computadores");

        // Alocação de professores e disciplinas
        System.out.println("\n========== ALOCAÇÃO DE PROFESSORES E DISCIPLINAS ==========");
        turmaUI.alocarProfessor(101, 1);
        turmaUI.alocarDisciplina(101, 1);
        turmaUI.alocarProfessor(102, 2);
        turmaUI.alocarDisciplina(102, 2);
        turmaUI.alocarProfessor(103, 3);

        // Matrícula de alunos
        System.out.println("\n========== MATRÍCULAS DE ALUNOS ==========");
        turmaUI.matricular(101, 1);
        turmaUI.matricular(101, 2);
        turmaUI.matricular(101, 3);
        turmaUI.matricular(101, 4);
        turmaUI.matricular(101, 5);
        turmaUI.matricular(101, 6);  // sexto aluno: turma cheia
        turmaUI.matricular(102, 1);
        turmaUI.matricular(102, 1);  // aluno já matriculado na mesma turma

        // Abertura de turmas
        System.out.println("\n========== ABERTURA DE TURMAS ==========");
        turmaUI.abrir(102);          // apenas 1 aluno matriculado
        turmaUI.matricular(102, 2);

        turmaUI.matricular(103, 3);
        turmaUI.matricular(103, 4);
        turmaUI.abrir(103);          // alunos e professor ok, mas sem disciplina alocada
        turmaUI.alocarDisciplina(103, 3);

        turmaUI.matricular(104, 5);
        turmaUI.matricular(104, 7);
        turmaUI.abrir(104);          // alunos ok, mas sem professor alocado

        turmaUI.abrir(101);
        turmaUI.abrir(102);
        turmaUI.abrir(103);

        // Exclusão lógica de alunos, professores e disciplinas
        System.out.println("\n========== EXCLUSÃO DE ALUNOS ==========");
        alunoUI.excluir(3);          // matriculado nas turmas 101 e 103
        alunoUI.excluir(6);
        alunoUI.excluir(6);          // já excluído
        alunoUI.excluir(99);         // inexistente

        System.out.println("\n========== EXCLUSÃO DE PROFESSORES ==========");
        professorUI.excluir(2);      // alocado na turma 102

        System.out.println("\n========== EXCLUSÃO DE DISCIPLINAS ==========");
        disciplinaUI.excluir(2);     // alocada na turma 102

        // Registros excluídos não participam de novas operações
        System.out.println("\n========== REGISTROS EXCLUÍDOS EM NOVAS OPERAÇÕES ==========");
        turmaUI.matricular(104, 6);          // aluno excluído
        turmaUI.alocarProfessor(104, 2);     // professor excluído
        turmaUI.alocarDisciplina(104, 2);    // disciplina excluída

        // Exibição de todos os alunos
        System.out.print("\n========== CONSULTA TODOS OS ALUNOS ==========");
        alunoUI.exibirAlunos();

        // Exibição de todos os professores
        System.out.print("\n========== CONSULTA TODOS OS PROFESSORES ==========");
        professorUI.exibirProfessores();

        // Exibição de todas as disciplinas
        System.out.print("\n========== CONSULTA TODAS AS DISCIPLINAS ==========");
        disciplinaUI.exibirDisciplinas();

        // Exibição de todas as turmas
        System.out.print("\n========== CONSULTA TODAS AS TURMAS ==========");
        turmaUI.exibirTurmas();

        // Exibição das pautas
        System.out.print("\n========== CONSULTA PAUTAS ==========");
        turmaUI.exibirPauta(101);
        turmaUI.exibirPauta(103);    // inclui o aluno excluído

        // Consulta das turmas de um aluno em específico
        System.out.print("\n========== TURMAS DE UM ALUNO ESPECÍFICO ==========");
        alunoUI.exibirTurmasDoAluno(1);
        alunoUI.exibirTurmasDoAluno(3);   // aluno excluído: continua aparecendo nas turmas

        // Consulta das turmas de um professor em específico
        System.out.print("\n========== TURMAS DE UM PROFESSOR ESPECÍFICO ==========");
        professorUI.exibirTurmasDoProfessor(1);
        professorUI.exibirTurmasDoProfessor(2);   // professor excluído

        // Consulta das turmas de uma disciplina em específico
        System.out.print("\n========== TURMAS DE UMA DISCIPLINA ESPECÍFICA ==========");
        disciplinaUI.exibirTurmasDaDisciplina(1);
        disciplinaUI.exibirTurmasDaDisciplina(2); // disciplina excluída

        // Tentativa de excluir turma já aberta
        System.out.println("\n========== EXCLUSÃO DE TURMAS ==========");
        turmaUI.excluir(101);

        // Exclusão de turma ainda não aberta
        turmaUI.excluir(104);

        turmaUI.exibirTurmas();
    }
}
