Algoritmo "semnome"
Var
   A : vetor [1..5,1..5] de inteiro
   cont1, cont2, impar, aux, soma: inteiro
Inicio

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara
   aux <- 0
   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 5 passo 1 faca
         se (cont1 = cont2) entao
            impar<-A[cont1, cont2] % 2
            se (impar = 1) entao
               soma <- aux +A[Cont1,Cont2]
               aux <- soma
            fimse
         fimse
      fimpara
   fimpara

   escreval (" A soma da diagonal principal:", soma)

Fimalgoritmo
