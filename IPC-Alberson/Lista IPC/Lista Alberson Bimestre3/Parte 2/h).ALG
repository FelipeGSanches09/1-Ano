Algoritmo "semnome"
Var
   A : vetor [1..5,1..5] de real
   B : vetor [1..5,1..5] de real
   Cont1, cont2 : inteiro

Inicio
   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         se (cont1 <> cont2) entao
            B[Cont1,Cont2] <- A[Cont1,Cont2] * 2
         senao
            B[Cont1,Cont2] <- A[Cont1,Cont2] * 3
         fimse
      fimpara
   fimpara

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (B[Cont1,Cont2])
      fimpara
   fimpara
Fimalgoritmo
