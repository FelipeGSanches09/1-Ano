Algoritmo "semnome"
Var
   A : vetor [1..10] de real
   B : vetor [1..10] de real
   C : vetor [1..10] de real
   Cont : inteiro

Inicio
   para Cont de 1 ate 10 passo 1 faca
      escreval ("Digite um número para o conjunto A")
      leia (A[Cont])
   fimpara

   para Cont de 1 ate 10 passo 1 faca
      escreval ("Digite um número para o conjunto B")
      leia (B[Cont])
   fimpara

   para Cont de 1 ate 10 passo 1 faca
      C[Cont] <- (A[Cont] + B[Cont]) ^ 2
   fimpara
   
   para Cont de 1 ate 10 passo 1 faca
      escreval ("Conjunto C:", C[Cont])
   fimpara

Fimalgoritmo