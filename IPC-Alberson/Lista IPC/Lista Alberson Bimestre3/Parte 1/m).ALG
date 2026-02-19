Algoritmo "semnome"
Var
   A : vetor [1..10] de real
   N : real
   Cont : inteiro
Inicio
   escreval ("Digite um número")
   leia (N)
   para Cont de 1 ate 10 passo 1 faca
      A[Cont]<-N*Cont
   fimpara
   escreval ("Tabuada do número", N)
   para Cont de 1 ate 10 passo 1 faca
      escreval (A[Cont])
   fimpara

Fimalgoritmo