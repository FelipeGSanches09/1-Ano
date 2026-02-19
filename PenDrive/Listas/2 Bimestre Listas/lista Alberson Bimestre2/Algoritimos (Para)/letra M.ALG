Algoritmo "semnome"
Var
   Cont : inteiro
   Med : real
   Soma : real
   n1 : real
   R : real
Inicio

   //Para
   escreval ("EStrutura Para")
   para Cont de 1 ate 10 passo 1 faca
      escreval ("Digite um número:")
      leia (n1)
      se (Cont=1) entao
         R<-n1
      senao
         Soma<-n1+R
         Med<-Soma/Cont
         R<-Soma
      Fimse
   Fimpara
   escreval ("A média de todos os valores é:", Med)
   escreval ("A soma de todos os valores é:", Soma)
   
   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   Cont<-1
   enquanto (Cont<=10) faca
      escreval ("Digite um número:")
      leia (n1)
      se (Cont=1) entao
         R<-n1
      senao
         Soma<-n1+R
         Med<-Soma/Cont
         R<-Soma
      Fimse
      Cont<-Cont+1
   Fimenquanto
   escreval ("A média de todos os valores é:", Med)
   escreval ("A soma de todos os valores é:", Soma)
   
   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   Cont<-1
   repita
      escreval ("Digite um número:")
      leia (n1)
      se (Cont=1) entao
         R<-n1
      senao
         Soma<-n1+R
         Med<-Soma/Cont
         R<-Soma
      Fimse
      Cont<-Cont+1
   ate (Cont>10)
   escreval ("A média de todos os valores é:", Med)
   escreval ("A soma de todos os valores é:", Soma)
   
Fimalgoritmo