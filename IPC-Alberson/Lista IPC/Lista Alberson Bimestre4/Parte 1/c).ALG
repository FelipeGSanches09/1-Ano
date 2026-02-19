Algoritmo "semnome"
Var
   n, cont, atual, ant, soma : inteiro

procedimento valor (x : inteiro)
Var
   soma : inteiro
   ant : inteiro
   atual : inteiro
   cont : inteiro
Inicio
   ant <-0
   atual <- 1
   escreval (" 1")
   para cont de 1 ate x-1 passo 1 faca
          soma <- atual + ant
          ant <- atual
          atual <- soma
          escreval (atual)
   fimpara
fimprocedimento

procedimento referencia (var x : inteiro)
Var
Inicio
       soma <- x + ant
       ant <- x
       x <- soma
fimprocedimento

Inicio
   escreval ("Digite um número")
   leia (n)

   valor (n)
   atual <- 1
   escreval ("")
   escreval (" 1")
   para cont de 1 ate n-1 passo 1 faca
        referencia (atual)
        escreval (atual)
   fimpara
Fimalgoritmo