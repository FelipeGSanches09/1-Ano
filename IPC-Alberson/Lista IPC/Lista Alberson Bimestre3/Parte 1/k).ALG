Algoritmo "semnome"
Var
   A : vetor [1..10] de real
   B : vetor [1..10] de real
   Cont : inteiro
Inicio
   Cont<-1
   enquanto (Cont<=10) faca
      se (A[Cont]>= 0) entao
         escreval ("Digite um número")
         leia (A[Cont])
         Cont<-Cont+1
      senao
         escreval ("Digite um número positivo")
      Fimse
   fimenquanto
   para Cont de 1 ate 10 passo 1 faca
      B[Cont]<-A[Cont]*-1
   fimpara
   para Cont de 1 ate 10 passo 1 faca
      escreval ("Conjunto B:", B[Cont])
   fimpara


Fimalgoritmo