Algoritmo "semnome"
Var
   Cont : inteiro
   R1 : real
   R2 : real
   R3 : real
   Gr : real
   Casa : inteiro
Inicio
   //Para
   escreval ("Estrutura Para")
   R2<-1
   escreval (" 1 grao na casa 1")
   para Cont de 1 ate 64 passo 1 faca
      se (Cont=1) entao
         R1<-2*Cont
         Gr<-R2+R1
         Casa<- Cont+1
         escreval (Gr," graos na casa", Casa)
         R3<-R1
         R2<-Gr
      senao
         R1<-2*R3
         Gr<- R2+R1
         Casa<- Cont+1
         escreval (Gr, " graos na casa", Casa)
         R3<-R1
         R2<-Gr
      Fimse
   Fimpara
   
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   R2<-1
   COnt<-1
   escreval (" 1 grao na casa 1")
   enquanto (Cont<=64) faca
      se (Cont=1) entao
         R1<-2*Cont
         Gr<-R2+R1
         Casa<- Cont+1
         escreval (Gr," graos na casa", Casa)
         R3<-R1
         R2<-Gr
      senao
         R1<-2*R3
         Gr<- R2+R1
         Casa<- Cont+1
         escreval (Gr, " graos na casa", Casa)
         R3<-R1
         R2<-Gr
      Fimse
      Cont<-Cont+1
   Fimenquanto
   
   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   R2<-1
   Cont<-1
   escreval (" 1 grao na casa 1")
   repita
      se (Cont=1) entao
         R1<-2*Cont
         Gr<-R2+R1
         Casa<- Cont+1
         escreval (Gr," graos na casa", Casa)
         R3<-R1
         R2<-Gr
      senao
         R1<-2*R3
         Gr<- R2+R1
         Casa<- Cont+1
         escreval (Gr, " graos na casa", Casa)
         R3<-R1
         R2<-Gr
      Fimse
      Cont<-Cont+1
   ate (Cont>64)

Fimalgoritmo