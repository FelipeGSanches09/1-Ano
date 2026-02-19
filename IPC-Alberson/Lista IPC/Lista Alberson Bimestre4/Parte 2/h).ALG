Algoritmo "semnome"
Var
   V_D : real
   Q_R : real


funcao reais (x: real; y : real) : real
var

inicio

   retorne y / x

fimfuncao


Inicio
   escreval ("Digite o valor do dólar americano em reais:")
   leia (V_D)
   escreval ("Digite a quantidade de reais:")
   leia (Q_R)

   V_D <- reais (V_D,Q_R)
   escreval ("Valor em dolares:")
   escreval (V_D)


Fimalgoritmo
