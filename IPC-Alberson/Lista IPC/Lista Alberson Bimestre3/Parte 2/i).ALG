Algoritmo "semnome"
Var
   A : vetor [1..7,1..7] de inteiro
   B : vetor [1..7,1..7] de inteiro
   Cont1, cont2, r, n, fat, aux : inteiro

Inicio
   para Cont2 de 1 ate 7 passo 1 faca
      para Cont1 de 1 ate 7 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara

   para Cont2 de 1 ate 7 passo 1 faca
      para Cont1 de 1 ate 7 passo 1 faca
         se (cont1 <> cont2) entao
            B[Cont1,Cont2] <- A[Cont1,Cont2] + cont1*10 + cont2*10
         senao
            R <- 1
            n <- A[cont1, cont2]
            para aux de 1 ate n passo 1 faca
               fat<- aux *R
               R<-fat
            fimpara
            B[cont1,cont2] <- fat
         fimse
      fimpara
   fimpara

   para Cont2 de 1 ate 7 passo 1 faca
      para Cont1 de 1 ate 7 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (B[Cont1,Cont2])
      fimpara
   fimpara
Fimalgoritmo