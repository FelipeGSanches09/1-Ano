Algoritmo "semnome"
Var
   Cont1 : inteiro
   Cont2 : inteiro
   Impar : real
   Fat : real
   R : real
Inicio

   //Para
   escreval ("Estrutura Para")
   para Cont1 de 1 ate 10 passo 1 faca
      Impar<-Cont1%2
      R<-1
      se (Impar=1) entao
         para Cont2 de 1 ate Cont1 passo 1 faca
            Fat<- Cont2*R
            R<-Fat
         Fimpara
         escreva ("Fatorial de", Cont1)
         escreval (" =", Fat)
      Fimse
   Fimpara

   //Enquanto
   escreval ("Estrutura Enquanto")
   Cont1<-1
   enquanto (Cont1<=10) faca
      Impar<-Cont1%2
      R<-1
      se (Impar=1) entao
         Cont2<-1
         enquanto (Cont2<=Cont1) faca
            Fat<- Cont2*R
            R<-Fat
            Cont2<-Cont2+1
         Fimenquanto
         escreva ("Fatorial de", Cont1)
         escreval (" =", Fat)
      Fimse
      Cont1<-Cont1+1
   Fimenquanto

   //Repita
   escreval ("Estrutura Repita")
   Cont1<-1
   repita
      Impar<-Cont1%2
      R<-1
      se (Impar=1) entao
         Cont2<-1
         repita
            Fat<- Cont2*R
            R<-Fat
            Cont2<-Cont2+1
         ate (Cont2>Cont1)
         escreva ("Fatorial de", Cont1)
         escreval (" =", Fat)
      Fimse
      Cont1<-Cont1+1
   ate (Cont1>10)

Fimalgoritmo