Algoritmo "semnome"
Var
   n : inteiro

procedimento valor (x: inteiro)
var
inicio
   se (x < 0) entao
         x <- x  * -1
   fimse
   escreval ("Valor positivo: ", x)
fimprocedimento

procedimento referencia (var x: inteiro)
var
inicio
   se (x < 0) entao
      x <- x  * -1
   fimse
fimprocedimento

Inicio
   escreval ("Digite um valor")
   leia (n)
   valor (n)
   referencia (n)

    escreval ("Valor positivo: ", n)

Fimalgoritmo