Algoritmo "semnome"
Var
   Cont : inteiro
   n1 : real
   R : real
Inicio
   //Para
   escreval ("Estrutura Para")
   escreval ("Digite um número:")
   leia (n1)
   para Cont de 0 ate 15 passo 1 faca
      R<- n1^Cont
      escreva (n1, " elevado a", Cont)
      escreval (" é =", R)
   Fimpara
   //Enquanto
   escreval("")
   escreval ("Estrutura  Enquanto")
   escreval ("Digite um número:")
   leia (n1)
   Cont<-0
   enquanto (Cont<=15) faca
      R<- n1^Cont
      escreva (n1, " elevado a", Cont)
      escreval (" é =", R)
      Cont<-Cont+1
   Fimenquanto
   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   escreval ("Digite um número")
   leia (n1)
   Cont<-0
   repita
      R<- n1^Cont
      escreva (n1, " elevado a", Cont)
      escreval (" é =", R)
      Cont<-Cont+1
   ate (Cont>15)
Fimalgoritmo