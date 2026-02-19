Algoritmo "semnome"
Var
   A : vetor [1..20] de real
   Maior : real
   Menor : real
   Media : real
   Soma : real
   Cont : inteiro
Inicio
   para Cont de 1 ate 20 passo 1 faca
      escreval ("Digite uma temperatura em ºC")
      leia (A[Cont])
   fimpara
   Menor  <- A[1]
   para Cont de 1 ate 20 passo 1 faca
      se (Maior < A[Cont]) entao
         Maior <- A[Cont]
      fimse
      se (Menor > A[Cont]) entao
         Menor <- A[Cont]
      fimse
      Soma <-Soma+ A[Cont]
   fimpara
   Media<-Soma/20
   escreval ("Média:", Media)
   escreval ("Maior:", Maior)
   escreval ("Menor:", Menor)


Fimalgoritmo