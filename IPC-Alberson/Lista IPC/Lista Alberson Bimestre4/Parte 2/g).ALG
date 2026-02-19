Algoritmo "semnome"
Var
   V_D : real
   Q_D : real


funcao dolar (x: real; y : real) : real
var

inicio

   retorne x * y

fimfuncao


Inicio
   escreval ("Digite o valor do dólar americano em reais:")
   leia (V_D)
   escreval ("Digite a quantidade de dólares americanos:")
   leia (Q_D)

   V_D <- dolar (V_D,Q_D)
   escreval ("Valor em reais:")
   escreval (V_D)


Fimalgoritmo
