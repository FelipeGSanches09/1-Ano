Algoritmo "semnome"
Var
   valor: real
   taxa : real
   temp, r : real

funcao calcula(x: real ; y: real ; z: real)  : real
Var
Inicio

   x <- x +(x*(y/100)*z)
   retorne x

fimfuncao
Inicio

   escreval ("Digite o valor da compra")
   leia (valor)
   escreval ("Digite o taxa da compra")
   leia (taxa)
   escreval ("Digite o tempo da compra")
   leia (temp)

   r <- calcula(valor,taxa,temp)

   escreval ("O valor da prestação é", r)



Fimalgoritmo