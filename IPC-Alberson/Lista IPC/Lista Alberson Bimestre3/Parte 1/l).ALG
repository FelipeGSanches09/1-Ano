Algoritmo "semnome"
Var
   A : vetor [1..10] de real
   B : vetor [1..10] de real
   Cont : inteiro

Inicio
   para Cont de 1 ate 10 passo 1 faca
      escreval ("Digite um número")
      leia (A[Cont])
   fimpara
   para Cont de 1 ate 10 passo 1 faca
      B[Cont]<-A[Cont]/2
   fimpara
   para Cont de 1 ate 10 passo 1 faca
      escreval (A[Cont], " dividido por 2 =", B[Cont])
   fimpara

Fimalgoritmo