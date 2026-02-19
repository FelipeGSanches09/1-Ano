Algoritmo "semnome"
Var
   V_D : real
   Q_D : real

procedimento valor (x: real; y : real)
var
   re: real
inicio

   Re <- x * y
   escreval ("Valor em reais:")
   escreval (Re)
fimprocedimento

procedimento referencia (var x: real; y : real)
var

inicio

   x <- x * y

fimprocedimento


Inicio
   escreval ("Digite o valor do dólar americano em reais:")
   leia (V_D)
   escreval ("Digite a quantidade de dólares americanos:")
   leia (Q_D)
   valor (V_D,Q_D)
   referencia (V_D,Q_D)
   escreval ("Valor em reais:")
   escreval (V_D)


Fimalgoritmo
