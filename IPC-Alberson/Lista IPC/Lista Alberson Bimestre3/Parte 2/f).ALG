Algoritmo "semnome"
Var
   A : vetor [1..5,1..4] de inteiro
   B : vetor [1..5,1..4] de inteiro
   cont1, cont2, R, aux, fat, n: inteiro
Inicio

   para Cont2 de 1 ate 4 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara

   para Cont2 de 1 ate 4 passo 1 faca
      para cont1 de 1 ate 5 passo 1 faca
         R <- 1
         n <- A[cont1, cont2]
         para aux de 1 ate n passo 1 faca
            fat<- aux *R
            R<-fat
         fimpara
         B[cont1,cont2] <- fat
      fimpara
   fimpara

   escreval ("Conjunto A")
   para Cont2 de 1 ate 4 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (A[Cont1,Cont2])
      fimpara
   fimpara

   escreval ("Conjunto B")
   para Cont2 de 1 ate 4 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (B[Cont1,Cont2])
      fimpara
   fimpara



Fimalgoritmo