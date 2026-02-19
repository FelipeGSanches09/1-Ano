Algoritmo "semnome"

Var
   a , b , c: inteiro

procedimento valor (x : inteiro; y : inteiro; z : inteiro)
var
   soma : inteiro
inicio
   soma <- x + y + z
   soma <- soma*soma
   escreval ("Soma = ", soma)

fimprocedimento

procedimento referencia (var x : inteiro; y : inteiro; z : inteiro)
var

inicio
   x <- x + y + z
   x <- x*x

fimprocedimento

Inicio
   escreval ("Digite um número")
   leia (a)
   escreval ("Digite um número")
   leia (b)
   escreval ("Digite um número")
   leia (c)
   valor (a,b,c)
   referencia (a,b,c)

   escreval ("Soma = ", a)

Fimalgoritmo