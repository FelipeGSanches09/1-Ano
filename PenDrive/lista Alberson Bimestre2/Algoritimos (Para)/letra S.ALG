Algoritmo "semnome"
Var
   Cont : inteiro
   S : inteiro
   n : inteiro
   M : real
   T : inteiro
Inicio

   //Para
   escreval ("Estrutura Para")
   escreval ("Digite um número")
   leia (n)
   para Cont de 1 ate 1 passo 1 faca
      se (n>0) entao
         S<-S+n
         T<- T+1
         escreval ("Digite um número")
         leia (n)
         Cont<-Cont-1
      Fimse
      Fimpara
      M<- S/T
      escreval ("A média é", M)
      escreval ("O total de valores é", T)
      escreval ("A soma dos valores é", S)



      //Enquanto
      escreval ("")
      escreval ("Estrutura Enquanto")
      escreval ("Digite um número")
      leia (n)
      enquanto (n>=0) faca
         S<-S+n
         T<- T+1
         escreval ("Digite um número")
         leia (n)
      Fimenquanto
      M<- S/T
      escreval ("A média é", M)
      escreval ("O total de valores é", T)
      escreval ("A soma dos valores é", S)



       //Repita
      escreval ("")
      escreval ("Estrutura Repita")
      escreval ("Digite um número")
      leia (n)
      repita
         S<-S+n
         T<- T+1
         escreval ("Digite um número")
         leia (n)
      ate (n<0)
      M<- S/T
      escreval ("A média é", M)
      escreval ("O total de valores é", T)
      escreval ("A soma dos valores é", S)

Fimalgoritmo