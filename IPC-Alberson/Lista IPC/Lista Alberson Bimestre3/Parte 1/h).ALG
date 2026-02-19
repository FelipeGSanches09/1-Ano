Algoritmo "semnome"
Var
   A : vetor [1..20] de real
   B : vetor [1..20] de real
   Cont1, Cont2 : inteiro
Inicio
      para Cont1 de 1 ate 20 passo 1 faca
           escreval ("Digite um número")
           leia (A[Cont1])
      fimpara
      Cont2<-20
      para Cont1 de 1 ate 20 passo 1 faca
           B[Cont2]<-A[Cont1]
           Cont2<-Cont2-1
           escreval ("Conjunto A", A[Cont1])
      fimpara
      para Cont1 de 1 ate 20 passo 1 faca
           escreval ("Conjunto B", B[Cont1])
      fimpara


Fimalgoritmo