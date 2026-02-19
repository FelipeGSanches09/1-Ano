Algoritmo "semnome"
Var
   r , n : inteiro

funcao somar (x : inteiro) : inteiro
Var
   cont, soma : inteiro
Inicio
      para cont de 1 ate x passo 1 faca
           soma <- soma + cont
      fimpara
      retorne soma
fimfuncao

Inicio

   escreval ("Digite um número")
   leia (n)
   r <- somar(n)
   escreval ("A soma dos primeiros números = ", r)


Fimalgoritmo