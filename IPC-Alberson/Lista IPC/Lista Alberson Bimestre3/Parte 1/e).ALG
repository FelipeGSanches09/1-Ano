Algoritmo "semnome"
Var
   A : vetor [1..15] de inteiro
   B : vetor [1..15] de real
   Cont1, Cont2 : inteiro
   Controla : inteiro

Inicio
   para Cont1 de 1 ate 15 passo 1 faca
      escreval ("Digite um número")
      leia (A[Cont1])
      B[Cont1]<-1

      para Cont2 de 1 ate A[Cont1] passo 1 faca
         B[Cont1]<- B[Cont1]*Cont2
      fimpara
   fimpara
   para Cont1 de 1 ate 15 passo 1 faca
      escreval ("Fatorial de", A[Cont1], " é ", B[Cont1])
   Fimpara


Fimalgoritmo