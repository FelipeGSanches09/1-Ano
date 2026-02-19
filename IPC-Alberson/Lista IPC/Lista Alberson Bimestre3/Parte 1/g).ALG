Algoritmo "semnome"
Var
   A : vetor [1..20] de real
   B : vetor [1..30] de real
   C : vetor [1..50] de real
   Cont, x : inteiro

Inicio
   x <-1
   para Cont de 1 ate 50 passo 1 faca
      se (Cont <= 20) entao
         escreval ("Digite um número")
         leia (A[Cont])
         C[Cont]<- A[Cont]
      fimse
      se (Cont > 20) entao
         escreval ("Digite mais um número")
         leia (B[x])
         C[Cont]<-B[x]
         x<-x+1
      fimse
   fimpara
   para Cont de 1 ate 50 passo 1 faca
      escreval (" Conjunto C:", C[Cont])
   fimpara


Fimalgoritmo