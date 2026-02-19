Algoritmo "semnome"
Var
   A : vetor [1..5,1..3] de real
   B : vetor [1..5,1..3] de real
   C : vetor [1..5,1..3] de real
   Cont1 : inteiro
   Cont2 : inteiro
Inicio
   para Cont1 de 1 ate 5 passo 1 faca
      para Cont2 de 1 ate 3 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara

   para Cont1 de 1 ate 5 passo 1 faca
      para Cont2 de 1 ate 3 passo 1 faca
         escreval ("Digite um número para o conjunto B")
         leia (B[Cont1,Cont2])
      fimpara
   fimpara

   para Cont1 de 1 ate 5 passo 1 faca
      para Cont2 de 1 ate 3 passo 1 faca
         C[Cont1,Cont2] <- A[Cont1,Cont2] + B[Cont1,Cont2]
      fimpara
   fimpara
   escreval ("")
   escreval ("A soma do conjunto A e o Conjunto B")
   para Cont1 de 1 ate 5 passo 1 faca
      para Cont2 de 1 ate 3 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (C[Cont1,Cont2])
      fimpara
   fimpara


Fimalgoritmo