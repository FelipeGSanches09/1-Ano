Algoritmo "semnome"
Var
   N : real
   M : real
   S : real
   T : inteiro
   Cont : inteiro
Inicio

   //Para
   escreval ("Estrutura Para")
   escreval ("Digite um número:")
   leia (N)
   S<-0
   T<-0
   para Cont de 1 ate 1 passo 1 faca
      se (N>=0) entao
         S<-S+N
         T<-T+1
         Cont<-Cont-1
         escreval ("Digite um número:")
         leia (N)
      Fimse
   Fimpara
   M <- S/T
   escreval ("A quantidade de valores positivos digitados é:", T)
   escreval ("A média de todos os valores é:", M)
   escreval ("A soma de todos os valores é:", S)

   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   escreval ("Digite um número:")
   leia (N)
   S<-0
   T<-0
   enquanto (N>=0) faca
      S<-S+N
      T<-T+1
      escreval ("Digite um número:")
      leia (N)
   Fimenquanto
   M <- S/T
   escreval ("A quantidade de valores positivos digitados é:", T)
   escreval ("A média de todos os valores é:", M)
   escreval ("A soma de todos os valores é:", S)

   //Repita
   escreval ("Estrutura Repita")
   escreval ("Digite um número:")
   leia (N)
   S<-0
   T<-0
   repita
      se (N>=0) entao
         S<-S+N
         T<-T+1
         escreval ("Digite um número:")
         leia (N)
      Fimse
   ate (N<0)
   M <- S/T
   escreval ("A quantidade de valores positivos digitados é:", T)
   escreval ("A média de todos os valores é:", M)
   escreval ("A soma de todos os valores é:", S)

Fimalgoritmo