Algoritmo "semnome"
Var
   A : vetor [1..15] de inteiro
   Cont : inteiro
   Ver : inteiro
   Par : inteiro

Inicio

   para Cont de 1 ate 15 passo 1 faca
      escreval ("Digite um valor para o conjunto A")
      leia (A[Cont])
   fimpara

   para Cont de 1 ate 15 passo 1 faca
      Ver <- A[Cont] % 2
      se (Ver = 0) entao
         Par <- Par + 1
      fimse
   fimpara

   escreval ("Pares:", Par)



Fimalgoritmo
