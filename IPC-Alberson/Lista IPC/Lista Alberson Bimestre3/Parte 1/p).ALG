Algoritmo "semnome"
Var
   A : vetor [1..12] de inteiro
   B : vetor [1..12] de inteiro
   Cont : inteiro
   Impar : inteiro
Inicio

   para Cont de 1 ate 12 passo 1 faca
      escreval ("Digite um valor para o Conjunto A")
      leia (A[Cont])
   fimpara

   para Cont de 1 ate 12 passo 1 faca
      Impar <- A[Cont]%2
      se (Impar = 1) entao
         B[Cont] <- A[Cont]*2
      senao
         B[Cont] <- A[Cont]
      fimse
   fimpara
   escreval ("           Numeros ímpares foram multiplicadis por 2")
   para Cont de 1 ate 12 passo 1 faca
      escreval (B[Cont])
   fimpara



Fimalgoritmo