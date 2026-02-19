Algoritmo "semnome"
Var
   A : vetor [1..8,1..6] de real
   B : vetor [1..8] de real
   cont1, cont2 : inteiro
   aux : real
Inicio
   para cont2 de 1 ate 8 passo 1 faca
      para cont1 de 1 ate 6 passo 1 faca
         escreval ("Digite um número")
         leia (A[cont1,cont2])
      fimpara
   fimpara

   para cont1 de 1 ate 8 passo 1 faca
      para cont2 de 1 ate 6 passo 1 faca
         B[cont1] <- B[cont1] + A[cont1,cont2]
      fimpara
   fimpara

   para cont1 de 1 ate 8 passo 1 faca
      escreval ("A soma da linha:", cont1)
      escreval (B[cont1])
   fimpara

Fimalgoritmo