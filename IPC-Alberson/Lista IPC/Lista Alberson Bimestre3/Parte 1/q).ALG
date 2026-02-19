Algoritmo "semnome"
Var
   A : vetor [1..15] de real
   B : vetor [1..15] de real
   Cont : inteiro
   Par : inteiro
Inicio

   para Cont de 1 ate 15 passo 1 faca
      escreval ("Digite um valor para o Conjunto A")
      leia (A[Cont])
   fimpara

   para Cont de 1 ate 15 passo 1 faca
      Par <- A[Cont]%2
      se (Par = 0) entao
         B[Cont] <- A[Cont]/2
      senao
         B[Cont] <- A[Cont]*1.5
      fimse
   fimpara
   escreval ("           Numeros pares foram divido por 2")
   escreval ("           Numeros ímpares foram multiplicados por 1.5")
   para Cont de 1 ate 15 passo 1 faca
      escreval (B[Cont])
   fimpara

Fimalgoritmo
