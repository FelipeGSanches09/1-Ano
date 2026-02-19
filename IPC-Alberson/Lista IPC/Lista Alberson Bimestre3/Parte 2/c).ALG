Algoritmo "semnome"
Var
   A : vetor [1..4,1..5] de real
   Cont1 : inteiro
   Cont2 : inteiro
Inicio

   para Cont2 de 1 ate 5  passo 1 faca
      para Cont1 de 1 ate 4 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 4 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (A[Cont1,Cont2])
      fimpara
   fimpara
   

Fimalgoritmo