Algoritmo "semnome"
Var
   Cont : inteiro
   Par : real
   S : real
   M : real
   N : inteiro
Inicio

   //Para
   escreval ("Estrutura Para")
   S<-0
   N<-0
   para Cont de 50 ate 70 passo 1 faca
      Par<-Cont%2
      se (Par=0) entao
         S<-S+Cont
         N<-N+1
      Fimse
   Fimpara
   M<-S/N
   escreval ("A soma dos valores pares de 50 até 70 é", S)
   escreval ("A média dos valores pares de 50 até 70 é", M)

   //Enquanto
   escreval ("Estrutura Enquanto")
   S<-0
   N<-0
   Cont<-50
   enquanto (Cont<=70) faca
      Par<-Cont%2
      se (Par=0) entao
         S<-S+Cont
         N<-N+1
      Fimse
      Cont<-Cont+1
   Fimenquanto
   M<-S/N
   escreval ("A soma dos valores pares de 50 até 70 é", S)
   escreval ("A média dos valores pares de 50 até 70 é", M)
   
   //Repita
   escreval ("Estrutura Repita")
   S<-0
   N<-0
   Cont<-50
   repita
      Par<-Cont%2
      se (Par=0) entao
         S<-S+Cont
         N<-N+1
      Fimse
      Cont<-Cont+1
   ate (Cont>70)
   M<-S/N
   escreval ("A soma dos valores pares de 50 até 70 é", S)
   escreval ("A média dos valores pares de 50 até 70 é", M)

Fimalgoritmo
