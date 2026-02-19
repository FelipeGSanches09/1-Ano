Algoritmo "semnome"
Var
   base, expo, f : inteiro

funcao pow ( x : inteiro; y : inteiro)   : inteiro
var
   r, cont : inteiro
inicio
   r <- 1
   para cont de 1 ate y passo 1 faca
      r <- r * x
   fimpara
   retorne r

fimfuncao
Inicio
   escreval ("Digite a base")
   leia (base)
   escreval ("Digite expo")
   leia (expo)
   escreva (base, " ^", expo)
   f <- pow(base,expo)

   escreval  (" =", f)
Fimalgoritmo