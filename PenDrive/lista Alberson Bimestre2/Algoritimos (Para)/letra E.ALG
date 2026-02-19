Algoritmo "semnome"
Var
   Cont : inteiro
   R : real
   Impar : real
Inicio
   //Para
   escreval ("Estrutura Para")
   escreval ("Os números impares de 0 até 20 são:")
   para Cont de 0 ate 20 passo 1 faca
      Impar<- Cont%2
      se (Impar=1) entao
         escreval (Cont)
      Fimse
   Fimpara
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   escreval ("Os números impares de 0 até 20 são:")
   Cont<- 0
   enquanto (Cont<=20) faca
      Impar<- Cont%2
      se (Impar=1) entao
         escreval (Cont)
      Fimse
      Cont<-Cont+1
   Fimenquanto
   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   escreval ("Os números impares de 0 até 20 são:")
   Cont<-0
   repita
      Impar<- Cont%2
      se (Impar=1) entao
         escreval (Cont)
      Fimse
      Cont<-Cont+1
   ate (Cont>20)

Fimalgoritmo