Algoritmo "semnome"
Var
   n : inteiro

procedimento valor (x: inteiro)
var
inicio
   se ((x%2 = 0) e (x%3 = 0)) entao
      escreval ("Valor inválido")
   senao
      escreval ("Este valor não é divisível por 2 e 3")
   fimse
fimprocedimento

procedimento referencia (var x: inteiro)
var
inicio
   se ((x%2 = 0) e (x%3 = 0)) entao
      x <- 1
   fimse
fimprocedimento

Inicio
   escreval ("Digite um valor")
   leia (n)
   valor (n)
   referencia (n)

   se (n = 1) entao
      escreval ("Valor inválido")
   senao
      escreval ("Este valor não é divisível por 2 e 3")
   fimse
Fimalgoritmo