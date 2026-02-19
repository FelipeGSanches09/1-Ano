Algoritmo "semnome"
Var
   Cont : inteiro
   Divisivel : real
Inicio
   //Para
   escreval ("Estrutura Para")
   escreval ("Os números menores que 200 divisíveis por 4 são:")
   para Cont de 1 ate 199 passo 1 faca
      Divisivel<- Cont%4
      se (Divisivel=0) entao
         escreval (Cont)
      Fimse
   Fimpara
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   escreval ("Os números menores que 200 divisíveis por 4 são:")
   Cont<- 1
   enquanto (Cont<200) faca
      Divisivel<- Cont%4
      se (Divisivel=0) entao
         escreval (Cont)
      Fimse
      Cont<-Cont+1
   Fimenquanto
   //Repita
   escreval ("")
   escreval ("Estrutura Enquanto")
   escreval ("Os números menores que 200 divisíveis por 4 são:")
   Cont<- 1
   repita
      Divisivel<- Cont%4
      se (Divisivel=0) entao
         escreval (Cont)
      Fimse
      Cont<-Cont+1
   ate (Cont>199)

Fimalgoritmo