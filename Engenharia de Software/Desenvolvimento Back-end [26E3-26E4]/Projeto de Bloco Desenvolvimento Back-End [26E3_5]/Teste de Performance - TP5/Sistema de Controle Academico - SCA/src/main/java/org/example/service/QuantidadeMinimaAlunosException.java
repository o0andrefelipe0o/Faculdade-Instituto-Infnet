package org.example.service;

// Turma com menos de dois alunos ativos não pode ser aberta.
public class QuantidadeMinimaAlunosException extends RuntimeException {

    public QuantidadeMinimaAlunosException(String mensagem) {
        super(mensagem);
    }
}
