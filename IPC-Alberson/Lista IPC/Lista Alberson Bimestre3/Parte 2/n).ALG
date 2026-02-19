Algoritmo "semnome"
Var
   A : vetor [1..7,1..7] de inteiro
   cont1, cont2, par, aux: inteiro
Inicio

   para Cont2 de 1 ate 7 passo 1 faca
      para Cont1 de 1 ate 7 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara
   aux <- 0
   para Cont2 de 1 ate 7 passo 1 faca
      para Cont1 de 1 ate 7 passo 1 faca
          par<-A[cont1, cont2] % 2
            se (par = 0) entao
               aux<- aux+1
            fimse
      fimpara
   fimpara
   
   escreval ("A quantidade de números pares:", aux)
Fimalgoritmo

