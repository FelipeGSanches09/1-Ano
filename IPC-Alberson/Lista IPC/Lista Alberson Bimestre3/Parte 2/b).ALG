Algoritmo "semnome"
Var
   A : vetor [1..7] de real
   B : vetor [1..7] de real
   C : vetor [1..7,1..2] de real
   Cont1 : inteiro
   Cont2 : inteiro
Inicio
   para Cont1 de 1 ate 7 passo 1 faca
      escreval ("Digite um número para o conjunto A")
      leia (A[Cont1])
   fimpara

   para Cont1 de 1 ate 7 passo 1 faca
      escreval ("Digite um número para o conjunto B")
      leia (B[Cont1])
   fimpara

   para Cont1 de 1 ate 2 passo 1 faca
      para Cont2 de 1 ate 7 passo 1 faca
         se (Cont1 = 1) entao
            C[Cont2,Cont1] <- A[Cont2]
         senao
            C[Cont2, Cont1] <- B[Cont2]
         fimse
      fimpara
   fimpara

   escreval ("Conjunto C")
   para Cont1 de 1 ate 2 passo 1 faca
      para Cont2 de 1 ate 7 passo 1 faca
         escreval ("Linha:", Cont2, " Coluna:", Cont1)
         escreval (C[Cont2,Cont1])
      fimpara
   fimpara
   
   
Fimalgoritmo


