Algoritmo "semnome"
Var

   n1 : inteiro

procedimento valor (x: inteiro)
var
   R1, fat : real
   Cont : inteiro
inicio
      r1 <- 1
   para Cont de 1 ate x passo 1 faca
      Fat<- Cont*R1
      R1<-Fat
   Fimpara
   escreva ("O fatorial de", x)
   escreval (" é", Fat)

fimprocedimento

procedimento referencia (var x: real)
var
   fat : real
   Cont, r1: inteiro
inicio

      r1 <-int (x)
      x<- 1
   para Cont de 1 ate r1 passo 1 faca
      Fat<- Cont*x
      x<-Fat
   Fimpara
fimprocedimento
Inicio
   escreval ("Digite um número inteiro:")
   leia (n1)
   valor (n1)
   
   escreva ("O fatorial de", n1)
    referencia (n1)
   escreval (" é", n1)
Fimalgoritmo