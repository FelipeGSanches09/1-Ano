Algoritmo "semnome"
Var
   Cont : inteiro
   R1 : inteiro
   R2 : inteiro
   F : inteiro
Inicio
   //Para
   escreval ("Estrutura Para")
   R1<-0
   R2 <-1
   F <- R1+R2
   para Cont de 1 ate 15 passo 1 faca
      escreval(F)
      R1<-R2
      R2<-F
   Fimpara

   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   R1<-0
   R2<-1
   Cont<-1
   F<- R1+R2
   enquanto (Cont<=15) faca
      escreval (F)
      F<- R1+R2
      R1<-R2
      R2<- F
      Cont<-Cont+1
   Fimenquanto

   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   R1<-0
   R2<-1
   Cont<-1
   F<- R1+R2
   repita
      escreval (F)
      F<- R1+R2
      R1<-R2
      R2<- F
      Cont<-Cont+1
   ate (Cont>15)

Fimalgoritmo