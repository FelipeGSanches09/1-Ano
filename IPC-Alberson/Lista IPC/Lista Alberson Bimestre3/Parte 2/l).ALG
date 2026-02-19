Algoritmo "semnome"
Var
   A : vetor [1..15,1..15] de inteiro
   cont1, cont2, par, aux, soma: inteiro
Inicio

   para Cont2 de 1 ate 15 passo 1 faca
      para Cont1 de 1 ate 15 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara
   aux <- 0
   para Cont2 de 1 ate 15 passo 1 faca
      para Cont1 de 1 ate 15 passo 1 faca
         se (cont1 = cont2) entao
            par<-A[cont1] % 2
            se (par = 0) entao
               soma <- aux +A[Cont1,Cont2]
               aux <- soma
            fimse
         fimse
      fimpara
   fimpara

   escreval ("A soma da diagonal principal:", soma)

Fimalgoritmo