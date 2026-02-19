Algoritmo "semnome"
Var
   A : vetor [1..10] de inteiro
   Cont : inteiro
   Ver : inteiro
   Impar : inteiro
   Por : real
   
Inicio

   para Cont de 1 ate 10 passo 1 faca
      escreval ("Digite um valor para o conjunto A")
      leia (A[Cont])
   fimpara

   para Cont de 1 ate 10 passo 1 faca
      Ver <- A[Cont] % 2
      se (Ver = 1) entao
         Impar <- Impar + 1
      fimse
   fimpara
   Por <- Impar * 10

   escreval ("Ímpares:", Impar, ", sendo", Por, "%")



Fimalgoritmo
