Algoritmo "semnome"
Var
   Cont : inteiro
   F : real
Inicio
   //Para
   escreval ("Estrutura Para")
   para Cont de 10 ate 100 passo 10 faca
      F<-(9* Cont + 160) /5
      escreval (Cont, "ºC para ºF=", F)
   Fimpara

   //Enquanto
   escreval ("Estrutura Enquanto")
   Cont<-10
   enquanto (Cont<=100) faca
      F<-(9* Cont +160) /5
      escreval (Cont, "ºC para ºF=", F)
      Cont<-Cont+10
   Fimenquanto
   
   //Repita
   escreval ("Estrutura Repita")
   Cont<-10
   repita
      F<-(9* Cont +160) /5
      escreval (Cont, "ºC para ºF=", F)
      Cont<-COnt+10
   ate (Cont>100)
Fimalgoritmo