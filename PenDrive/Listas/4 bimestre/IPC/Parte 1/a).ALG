Algoritmo "semnome"
Var
   valor: real
   taxa : real
   temp : real
procedimento referencia(x: real ; y: real ; z: real)
Var
   prest : real
Inicio

   prest <- x+(x*(y/100)*z)
   escreval ("O valor da prestação é:", prest)


fimprocedimento
procedimento parametro(var x: real ; y: real ; z: real)
Var
Inicio

   x <- x+(x*(y/100)*z)



fimprocedimento
Inicio

   escreval ("Digite o valor da compra")
   leia (valor)
   escreval ("Digite o taxa da compra")
   leia (taxa)
   escreval ("Digite o tempo da compra")
   leia (temp)
   referencia(valor,taxa,temp)
   
   parametro(valor,taxa,temp)
   
   escreval ("O valor da prestação é", valor)


   
Fimalgoritmo