Algoritmo "semnome"
Var
   Cont : inteiro
   R : real
   n1 : real
Inicio
   //Para
   escreval ("Estrutura Para")
   escreval ("Digite um número")
   leia (n1)
   escreval ("Tabuada de", n1)
   para Cont de 1 ate 10 passo 1 faca
      R<- n1*Cont
      escreva (n1, " x", Cont)
      escreval (":", R)
   Fimpara
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   escreval ("Digite um número")
   leia (n1)
   escreval ("Tabuada de", n1)
   Cont <-1
   enquanto (Cont<=10) faca
      R<- n1*Cont
      escreva (n1, " x", Cont)
      escreval (":", R)
      Cont<-Cont+1
   Fimenquanto
   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   escreval ("Digite um número")
   leia (n1)
   escreval ("Tabuada de", n1)
   Cont <-1
   repita
      R<- n1*Cont
      escreva (n1, " x", Cont)
      escreval (":", R)
      Cont<-Cont+1
   ate (Cont>10)

Fimalgoritmo