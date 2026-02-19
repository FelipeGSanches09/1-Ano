Algoritmo "semnome"
Var
   A : vetor [1..4,1..5] de real
   B : vetor [1..4,1..5] de real

   cont1, cont2 : inteiro
Inicio

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 4 passo 1 faca
         escreval ("Digite uma temperatura em ºC para o conjunto A")
         leia (A[cont1,cont2])
      fimpara
   fimpara

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 4 passo 1 faca
         B[Cont1,Cont2]<- (9* A[Cont1,Cont2] + 160) /5
      fimpara
   fimpara

   escreval ("Conjunto A em ºC")
   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 4 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (A[Cont1,Cont2])
      fimpara
   fimpara
   
   escreval ("Conjunto B em ºF")
   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 4 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (B[Cont1,Cont2])
      fimpara
   fimpara



Fimalgoritmo