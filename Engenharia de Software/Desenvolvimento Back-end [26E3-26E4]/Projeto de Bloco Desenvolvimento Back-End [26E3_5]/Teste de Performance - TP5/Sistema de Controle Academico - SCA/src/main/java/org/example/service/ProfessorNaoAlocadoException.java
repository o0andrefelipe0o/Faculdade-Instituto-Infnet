package org.example.service;

// Turma sem professor alocado não pode ser aberta.
public class ProfessorNaoAlocadoException extends RuntimeException {

    public ProfessorNaoAlocadoException(String mensagem) {
        super(mensagem);
    }
}
