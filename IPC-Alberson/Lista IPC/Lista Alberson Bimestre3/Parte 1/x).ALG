   Algoritmo "semnome"
   Var
      A : vetor [1..6] de real
      B : vetor [1..6] de real
      Cont : inteiro
      aux : inteiro
   Inicio
      para Cont de 1 ate 6 passo 1 faca
         escreval ("Digite um número para o conjunot A")
         leia (A[Cont])
      fimpara

      aux <- 2
      para Cont de 1 ate 6 passo 2 faca
         B[Cont] <- A[aux]
         aux <- aux + 2
      fimpara

      aux <- 1
      para Cont de 2 ate 6 passo 2 faca
         B[Cont] <- A[aux]
         aux <- aux + 2
      fimpara

      para Cont de 1 ate 6 passo 1 faca
         escreval ("Conjunto A", A[Cont])
      fimpara

      para Cont de 1 ate 6 passo 1 faca
         escreval ("Conjunto B", B[Cont])
      fimpara


   Fimalgoritmo