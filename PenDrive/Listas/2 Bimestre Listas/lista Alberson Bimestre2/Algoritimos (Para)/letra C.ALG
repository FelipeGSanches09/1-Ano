Algoritmo "semnome"
Var
   Cont: inteiro
   R : real
Inicio
   //Para
   escreval ("Estrutura Para")
   para Cont de 1 ate 100 passo 1 faca
      R<- Cont* (Cont+1)/2
   Fimpara
   escreval ("A soma dos primeiros 100 números é:", R)
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   Cont<-1
   enquanto (Cont<=100) faca
      R<- Cont*(Cont+1)/2
      Cont<- Cont+1
   Fimenquanto
   escreval ("A soma dos primeiros 100 números é:", R)
   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   Cont<-1
   repita
     R<- Cont*(Cont+1)/2
     Cont<-Cont+1
   ate (Cont>100)
   escreval ("A soma dos primeiros 100 números é:", R)

Fimalgoritmo