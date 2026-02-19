Algoritmo "semnome"
Var
   A : vetor [1..10] de inteiro
   C : vetor [1..10, 1..3] de inteiro
   cont1, cont2, R, aux, fat, n : inteiro
Inicio

   para cont1 de 1 ate 10 passo 1 faca
      escreval ("Digite um número")
      leia (A[cont1])
   fimpara

   para cont2 de 1 ate 3 passo 1 faca
      se (cont2 = 1) entao
         para cont1 de 1 ate 10 passo 1 faca
            C[cont1,cont2] <- A[cont1] + 5
         fimpara
      senao
         se (cont2 = 2) entao
            para cont1 de 1 ate 10 passo 1 faca
               R <- 1
               n<-A[cont1]
               para aux de 1 ate n passo 1 faca
                  fat<- aux *R
                  R<-fat
               fimpara
               C[cont1,cont2] <- fat

            fimpara
         senao
            para cont1 de 1 ate 10 passo 1 faca
               C[cont1,cont2] <- A[cont1] * A[cont1]
            fimpara
         fimse
      fimse
   fimpara

   escreval ("Conjunto C")
   para cont2 de 1 ate 3 passo 1 faca
      para cont1 de 1 ate 10 passo 1 faca
         escreval ("Linha:", cont1, " Coluna:", cont2)
         escreval (C[cont1,cont2])
      fimpara
   fimpara


Fimalgoritmo