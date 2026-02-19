Algoritmo "semnome"
Var
   A : vetor [1..8] de real
   B : vetor [1..8] de real
   Cont : inteiro
Inicio
      para Cont de 1 ate 8 passo 1 faca
           escreval ("Digite um valor")
           leia (A[Cont])
           B[Cont]<-A[Cont]*3
      fimpara
      para Cont de 1 ate 8 passo 1 faca
           escreval ("Resultado da", Cont, "º multiplicação:", B[Cont])
      fimpara
Fimalgoritmo