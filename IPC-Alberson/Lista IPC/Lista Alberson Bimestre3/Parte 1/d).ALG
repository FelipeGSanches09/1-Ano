Algoritmo "semnome"
Var
   A : vetor [1..15] de real
   B : vetor [1..15] de real
   Cont : inteiro
Inicio
      para Cont de 1 ate 15 passo 1 faca
           escreval ("Digite um número")
           leia (A[Cont])
           B[Cont]<- A[Cont]^2
      fimpara
      para Cont de 1 ate 15 passo 1 faca
           escreval (A[Cont], " elevado a 2 =", B[Cont])
      fimpara


Fimalgoritmo