Algoritmo "semnome"
Var
   A : vetor [1..4] de inteiro
   B : vetor [1..4] de inteiro
   C : vetor [1..4] de inteiro
   D : vetor [1..4] de inteiro
   Ee : vetor [1..4,1..4] de inteiro
   cont1, cont2, R, n, aux, fat : inteiro

Inicio
   para cont1 de 1 ate 4 passo 1 faca
      escreval ("Digite um número para o conjunto A")
      leia (A[cont1])
   fimpara

   para cont1 de 1 ate 4 passo 1 faca
      escreval ("Digite um número para o conjunto B")
      leia (B[cont1])
   fimpara

   para cont1 de 1 ate 4 passo 1 faca
      escreval ("Digite um número para o conjunto C")
      leia (C[cont1])
   fimpara

   para cont1 de 1 ate 4 passo 1 faca
      escreval ("Digite um número para o conjunto D")
      leia (D[cont1])
   fimpara

   para cont1 de 1 ate 4 passo 1 faca
      se (cont1 = 1) entao
         para cont2 de 1 ate 4 passo 1 faca
            Ee[cont1,cont2] <- A[cont2] * 2
         fimpara
      senao
         se (cont1 = 2) entao
            para cont2 de 1 ate 4 passo 1 faca
               Ee[cont1,cont2] <- B[cont2] * 3
            fimpara
         senao
            se (cont1 = 3) entao
               para cont2 de 1 ate 4 passo 1 faca
                  Ee[cont1,cont2] <- C[cont2] * 4
               fimpara
            senao
               se (cont1 = 4) entao
                  para cont2 de 1 ate 4 passo 1 faca
                     R <- 1
                     n<-D[cont2]
                     para aux de 1 ate n passo 1 faca
                        fat<- aux *R
                        R<-fat
                     fimpara
                     Ee[cont1,cont2] <- fat
                  fimpara
               fimse
            fimse
         fimse
      fimse
   fimpara

   escreval ("Conjunto E")
   para cont1 de 1 ate 4 passo 1 faca
      para cont2 de 1 ate 4 passo 1 faca
         escreval ("Linha:", cont1, " Coluna:", cont2)
         escreval (Ee[cont1,cont2])
      fimpara
   fimpara


Fimalgoritmo