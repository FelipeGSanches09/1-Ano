Algoritmo "semnome"
Var
   Cont : inteiro
   R : real
Inicio
   //Para
   escreval ("Estrutura Para")
   para Cont de 15 ate 200 passo 1 faca
      R<- Cont^2
      escreval (Cont, " elevado a 2 é", R)
   Fimpara

   //Enquanto
   escreval ("")
   escreval ("Estrutura Para")
   Cont<-15
   enquanto (Cont<=200) faca
      R<- Cont^2
      escreval (Cont, " elevado a 2 é", R)
      Cont<-Cont+1
   Fimenquanto

   //Repita
   escreval("")
   escreval ("Estrutura Repita")
   Cont<-15
   repita
      R<- Cont^2
      escreval (Cont, " elevado a 2 é", R)
      Cont<- Cont+1
   Ate (Cont>200)
Fimalgoritmo