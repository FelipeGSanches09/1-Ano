Algoritmo "semnome"
Var
  A : vetor [1..6,1..5] de inteiro
  B : vetor [1..6,1..5] de inteiro
  cont1, cont2, par : inteiro
Inicio

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 6 passo 1 faca
         escreval ("Digite um número para o conjunto A")
         leia (A[Cont1,Cont2])
      fimpara
   fimpara

   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 6 passo 1 faca
         par <- A[Cont1,Cont2] % 2
         se (par = 0) entao
            B[Cont1,Cont2] <- A[Cont1,Cont2] + 5
         senao
            B[Cont1,Cont2] <- A[Cont1,Cont2] - 4
         fimse
      fimpara
   fimpara
   
   escreval ("O Conjunto B")
   para Cont2 de 1 ate 5 passo 1 faca
      para Cont1 de 1 ate 6 passo 1 faca
         escreval ("Linha:", Cont1, " Coluna:", Cont2)
         escreval (B[Cont1,Cont2])
      fimpara
   fimpara
Fimalgoritmo
