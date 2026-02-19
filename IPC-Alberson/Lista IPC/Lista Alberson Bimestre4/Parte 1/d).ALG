Algoritmo "semnome"
Var
   base, expo : inteiro

procedimento valor (x : inteiro; y : inteiro)
var
   r, cont : inteiro
inicio
   r <- 1
   para cont de 1 ate y passo 1 faca
      r <- r * x
   fimpara
   escreval (x, " ^", y, " =", r)

fimprocedimento

procedimento referencia (var x : inteiro; y : inteiro)
var
   r, cont : inteiro
inicio
   r <- 1
   para cont de 1 ate y passo 1 faca
      r <- r * x
   fimpara
   x <- r

fimprocedimento
Inicio
   escreval ("Digite a base")
   leia (base)
   escreval ("Digite expo")
   leia (expo)
   valor (base,expo)
   escreva (base, " ^", expo)
   referencia (base,expo)
   
   escreval  (" =", base)
Fimalgoritmo