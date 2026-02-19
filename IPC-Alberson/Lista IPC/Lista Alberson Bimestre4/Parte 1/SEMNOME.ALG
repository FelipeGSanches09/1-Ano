Algoritmo "semnome"
Var
   n : inteiro
   par : caractere
procedimento valor (x : inteiro)
var

inicio
     se (n%2 = 0) entao
        par <- "verdadeiro"
     senao
          par <- "falso"
     fimse
     se (par = "verdadeiro") entao
        escreval ("Par")
     senao
          escreval ("Impar")
     
fimprocedimento

Inicio
      escreval ("Digite um número")
      leia (n)
     valor (n)


Fimalgoritmo