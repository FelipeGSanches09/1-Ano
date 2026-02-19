Algoritmo "semnome"
Var
   A : vetor [1..20] de real
   B : vetor [1..20] de real
   C : vetor [1..20] de real
   Cont : inteiro
Inicio
      para Cont de 1 ate 20 passo 1 faca
           escreval ("Digite um número")
           leia (A[Cont])
           escreval ("Digite outro número")
           leia (B[Cont])
           C[Cont]<- A[Cont]-B[Cont]
      fimpara
      para Cont de 1 ate 20 passo 1 faca
           escreval (A[Cont], " - ", B[Cont], " = ", C[Cont])
      Fimpara


Fimalgoritmo