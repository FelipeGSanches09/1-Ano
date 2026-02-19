Algoritmo "semnome"
Var
   A : vetor [1..4,1..5] de real
   B : vetor [1..4] de real
   C : vetor [1..5] de real
   cont1, cont2 : inteiro
   aux : real
Inicio
   para cont1 de 1 ate 4 passo 1 faca
      para cont2 de 1 ate 5 passo 1 faca
         escreval ("Digite um número")
         leia (A[cont1,cont2])
      fimpara
   fimpara

   para cont1 de 1 ate 4 passo 1 faca
      para cont2 de 1 ate 5 passo 1 faca
         B[cont1] <- B[cont1] + A[cont1,cont2]
      fimpara
   fimpara
   
   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 4 passo 1 faca
         C[cont2] <- C[cont2] + A[cont1,cont2]
      fimpara
   fimpara

   para cont1 de 1 ate 4 passo 1 faca
      escreval ("A soma da linha:", cont1)
      escreval (B[cont1])
   fimpara
   
   para cont1 de 1 ate 5 passo 1 faca
      escreval ("A soma da coluna:", cont1)
      escreval (C[cont1])
   fimpara

Fimalgoritmo
