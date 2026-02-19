Algoritmo "semnome"
Var
   A : vetor [1..12] de real
   B : vetor [1..12] de real
   C : vetor [1..24] de real
   Cont : inteiro
   aux : inteiro
   Div1 : real
   Div2 : real
Inicio
   Cont <- 1
   enquanto (Cont <= 12) faca
      escreval ("Digite um valor para o conjunto A")
      leia (aux)
      Div1 <- aux % 2
      Div2 <- aux % 3
      se ((Div1 = 0) e (Div2 = 0)) entao
         A[Cont] <- aux
         Cont <- Cont + 1
      senao
         escreval ("Apenas valores divisíveis por 2 e 3 são permitidos")
      fimse
   fimenquanto

   Cont <- 1
   enquanto (Cont <= 12) faca
      escreval ("Digite um valor para o conjunto B")
      leia (aux)
      Div1 <- aux % 5
      se (Div1 = 0) entao
         B[Cont] <- aux
         Cont <- Cont + 1
      senao
         escreval ("Apenas valores divisíveis por 5 são permitidos")
      fimse
   fimenquanto

   aux <- 1
   para Cont de 1 ate 24 passo 1 faca
      se (Cont <= 12) entao
         C[Cont] <- A[Cont]
      senao
         C[Cont] <- B[aux]
         aux <- aux + 1
      fimse
   fimpara

   para Cont de 1 ate 24 passo 1 faca
      escreval ("Conjunto C:", C[Cont])
   fimpara

Fimalgoritmo
