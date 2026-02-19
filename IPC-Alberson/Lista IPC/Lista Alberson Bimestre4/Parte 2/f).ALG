Algoritmo "semnome"

Var
   a , b , c: inteiro

funcao quadrado (var x : inteiro; y : inteiro; z : inteiro)  : inteiro
var

inicio
   x <- x + y + z
   retorne x*x

fimfuncao

Inicio
   escreval ("Digite um número")
   leia (a)
   escreval ("Digite um número")
   leia (b)
   escreval ("Digite um número")
   leia (c)

   a <- quadrado(a,b,c)

   escreval ("Quadrado da soma = ", a)

Fimalgoritmo