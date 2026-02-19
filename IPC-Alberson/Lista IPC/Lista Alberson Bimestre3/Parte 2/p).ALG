Algoritmo "semnome"
Var
   A : vetor [1..10,1..7] de inteiro
   cont1, cont2, impar, par: inteiro
   aux, ver : real
Inicio

   para Cont2 de 1 ate 7 passo 1 faca
      para Cont1 de 1 ate 10 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara
   para Cont2 de 1 ate 7 passo 1 faca
      para Cont1 de 1 ate 10 passo 1 faca
          ver<-A[cont1, cont2] % 2
            se (ver = 0) entao
               par <- par + 1
            senao
                 impar <- impar + 1
            fimse
      fimpara
   fimpara
   aux <- (par * 100)/70
   ver <- 100 - aux
   escreval ("A porcentagem de números pares:", aux, "%")
   escreval ("A porcentagem de números ímpares:", aux, "%")
Fimalgoritmo
