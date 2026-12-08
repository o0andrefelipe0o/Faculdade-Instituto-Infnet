package org.example.service;

// Turma sem disciplina alocada não pode ser aberta.
public class DisciplinaNaoAlocadaException extends RuntimeException {

    public DisciplinaNaoAlocadaException(String mensagem) {
        super(mensagem);
    }
}
