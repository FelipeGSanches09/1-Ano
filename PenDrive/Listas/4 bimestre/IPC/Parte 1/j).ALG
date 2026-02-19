Algoritmo "semnome"
Var
   n : inteiro

procedimento valor (x: inteiro)
var
inicio
   se ((x%2 = 0) e (x%3 = 0)) entao
      escreval ("Este valor é divisível por 2 e 3")
   senao
      escreval ("Valor inválido")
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
      escreval ("Este valor é divisível por 2 e 3")
   senao
      escreval ("Valor inválido")
   fimse
Fimalgoritmo