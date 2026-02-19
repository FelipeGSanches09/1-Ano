Algoritmo "semnome"
Var
   A : vetor [1..20] de real
   B : vetor [1..20] de real
   Cont : inteiro
Inicio
   para Cont de 1 ate 20 passo 1 faca
      escreval ("Digite um número")
      leia (A[Cont])
   fimpara
   para Cont de 1 ate 20 passo 1 faca
      B[Cont]<-Cont*10+A[Cont]
      escreval ("Conjunto B:", B[Cont])
   fimpara

Fimalgoritmo