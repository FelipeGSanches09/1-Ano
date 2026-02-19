Algoritmo "semnome"
Var
   N : real
   M : real
   Maior : real
   Menor : real
   Cont : inteiro
Inicio
   //Para
   escreval ("Estrutura Para")
   escreval ("Digite um número:")
   leia (N)
   Maior<-N
   Menor<-N
   para Cont de 1 ate 1 passo 1 faca
      se (N>=0) entao
         se (N>Maior) entao
            Maior<-N
         Fimse
         se (N<Menor) entao
            Menor<-N
         Fimse
         escreval ("Digite um número:")
         leia (N)
         Cont<-Cont-1
      Fimse
   Fimpara
   escreval ("O maior valor digitado é", Maior)
   escreval ("O menor valor digitado é", Menor)

   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   escreval ("Digite um número:")
   leia (N)
   Maior<-N
   Menor<-N
   enquanto (N>=0) faca
      se (N>Maior) entao
         Maior<-N
      Fimse
      se (N<Menor) entao
         Menor<-N
      Fimse
      escreval ("Digite um número:")
      leia (N)
   Fimenquanto
   escreval ("O maior valor digitado é", Maior)
   escreval ("O menor valor digitado é", Menor)

   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   escreval ("Digite um número:")
   leia (N)
   Maior<-N
   Menor<-N
   se (N>0) entao
      repita
         se (N>Maior) entao
            Maior<-N
         Fimse
         se (N<Menor) entao
            Menor<-N
         Fimse
         escreval ("Digite um número:")
         leia (N)
      ate (N<0)
   Fimse
   escreval ("O maior valor digitado é", Maior)
   escreval ("O menor valor digitado é", Menor)


Fimalgoritmo