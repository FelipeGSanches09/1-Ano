Algoritmo "semnome"

Var
   F : real


procedimento valor (x : real)
var
   c : real
inicio

   C <- (x-32)*(5/9)
   escreval ("Resultado em °C:")
   escreval (C)
fimprocedimento

procedimento referencia (var x : real)
var
inicio

   x <- (x-32)*(5/9)

fimprocedimento
Inicio
   escreval ("Digite a temperatura em °F:")
   leia (F)
   valor (f)
   referencia (f)
   escreval ("Resultado em °C:")
   escreval (f)



Fimalgoritmo
