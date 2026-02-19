Algoritmo "semnome"
Var
   A : vetor [1..25] de real
   B : vetor [1..25] de real
   Cont : inteiro
Inicio
   para Cont de 1 ate 25 passo 1 faca
      escreval ("Digite um temperatura em graus Celsius")
      leia (A[Cont])
      B[Cont]<- (9*A[Cont]+160)/5
   fimpara
   para Cont de 1 ate 25 passo 1 faca
        escreval (A[Cont], "ºC é", B[Cont], "ºF")
   fimpara

Fimalgoritmo