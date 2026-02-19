Algoritmo "semnome"
Var
   Cont1 : inteiro
   Cont2 : inteiro
   n1 : inteiro
   R1 : real
   Soma : real
   Fat : real
   R2 : real
Inicio

   //Para
   escreval ("Estrutura Para")
   para Cont1 de 1 ate 15 passo 1 faca
      escreval ("Digite um número inteiro:")
      leia (n1)
      R1<-1
      para Cont2 de 1 ate n1 passo 1 faca
         Fat<- Cont2*R1
         R1<-Fat
      Fimpara
      escreva ("O fatorial de", n1)
      escreval (" é", Fat)
      se (Cont1=1) entao
         R2<-Fat
      senao
         Soma<-Fat+R2
         R2<-Soma
      Fimse
   Fimpara
   escreval ("A somatória de todos os fatoriais é:", Soma)

   //Enquanto
   escreval ("")
   escreval ("Estrutura Enquanto")
   Cont1<-1
   enquanto (Cont1<=15) faca
      escreval ("Digite um número inteiro:")
      leia (n1)
      R1<-1
      Cont2<-1
      enquanto (Cont2<=n1) faca
         Fat<- Cont2*R1
         R1<-Fat
         Cont2<-Cont2+1
      Fimenquanto
      escreva ("O fatorial de", n1)
      escreval (" é", Fat)
      se (Cont1=1) entao
         R2<-Fat
      senao
         Soma<-Fat+R2
         R2<-Soma
      Fimse
      Cont1<-COnt1+1
   Fimenquanto
   escreval ("A somatória de todos os fatoriais é:", Soma)


   //Repita
   escreval ("")
   escreval ("Estrutura Repita")
   Cont1<-1
   repita
      escreval ("Digite um número inteiro:")
      leia (n1)
      R1<-1
      Cont2<-1
      repita
         Fat<- Cont2*R1
         R1<-Fat
         Cont2<-Cont2+1
      ate (Cont2>n1)
      escreva ("O fatorial de", n1)
      escreval (" é", Fat)
      se (Cont1=1) entao
         R2<-Fat
      senao
         Soma<-Fat+R2
         R2<-Soma
      Fimse
      Cont1<-COnt1+1
   ate (Cont1>15)
   escreval ("A somatória de todos os fatoriais é:", Soma)


Fimalgoritmo