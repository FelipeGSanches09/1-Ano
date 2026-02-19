Algoritmo "semnome"
Var
   n : inteiro
   
procedimento referencia (x : inteiro)
Var
   cont, soma : inteiro
Inicio
      para cont de 1 ate x passo 1 faca
           soma <- soma + cont
           
      fimpara
      escreval ("A soma dos", x, " primeiros números = ", soma)
fimprocedimento
procedimento valor (var x : inteiro)
Var
   cont, soma : inteiro
Inicio
      para cont de 1 ate x passo 1 faca
           soma <- soma + cont

      fimpara
      x<-soma

fimprocedimento
Inicio



   escreval ("Digite um número")
   leia (n)
   referencia (n)
   valor (n)
   escreval ("A soma dos primeiros números = ", n)


Fimalgoritmo