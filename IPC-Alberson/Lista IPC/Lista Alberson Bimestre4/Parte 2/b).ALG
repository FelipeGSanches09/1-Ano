Algoritmo "semnome"
Var
   n, cont, atual, ant, soma, r : inteiro


funcao fibo (x : inteiro) : inteiro
Var
Inicio
       atual <- x + ant
       ant <- x
       x <- atual
       retorne x
fimfuncao

Inicio
   escreval ("Digite um número")
   leia (n)


   atual <- 1
   escreval ("")
   escreval (" 1")
   para cont de 1 ate n-1 passo 1 faca
        r <-  fibo(atual)
        escreval (r)
   fimpara
Fimalgoritmo