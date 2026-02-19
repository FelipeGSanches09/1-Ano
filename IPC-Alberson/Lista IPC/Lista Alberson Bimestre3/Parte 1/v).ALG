Algoritmo "semnome"
Var
   A : vetor [1..30] de inteiro
   Cont : inteiro
   Ver : inteiro
   Par : inteiro
   Impar : inteiro

Inicio

   para Cont de 1 ate 30 passo 1 faca
      escreval ("Digite um valor para o conjunto A")
      leia (A[Cont])
   fimpara
   
   para Cont de 1 ate 30 passo 1 faca
      Ver <- A[Cont] % 2
      se (Ver = 0) entao
         Par <- Par + 1
      senao
         Impar <- Impar + 1
      fimse
   fimpara
   
   escreval ("Pares:", Par)
   escreval ("Ímpares:", Impar)
   

Fimalgoritmo