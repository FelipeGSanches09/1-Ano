Algoritmo "semnome"
Var
   Cont : inteiro
   R : real
   Par : real
Inicio
   //Para
   escreval ("Estrutura Para")
   para Cont de 1 ate 500 passo 1 faca
      Par<- Cont%2
      se (Par=0) entao
         R<- R+Cont
      Fimse
   Fimpara
   escreval ("A somatória é:", R)
   R<-0
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   Cont<-1
   enquanto (Cont<=500) faca
      Par<-Cont%2
      se (Par=0) entao
         R<- R+Cont
      Fimse
      Cont<-Cont+1
   Fimenquanto
   escreval ("A somatória é:", R)
   R<-0
   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   Cont<-1
   repita
      Par<-Cont%2
      se (Par=0) entao
         R<- R+Cont
      Fimse
      Cont<-Cont+1
   ate (Cont>500)
   escreval ("A somatória é:", R)

Fimalgoritmo