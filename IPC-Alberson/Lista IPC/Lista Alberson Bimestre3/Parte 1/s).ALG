Algoritmo "semnome"
Var
   A : vetor [1..6] de inteiro
   B : vetor [1..6] de inteiro
   C : vetor [1..12] de inteiro
   Cont : inteiro
   aux : inteiro
   Par : inteiro
Inicio
   Cont <- 1
   enquanto (Cont <= 6) faca
      escreval ("Digite um valor para o conjunto A")
      leia (aux)
      Par <- aux % 2
      se (Par = 0) entao
         A[Cont] <- aux
         Cont <- Cont + 1
      senao
         escreval ("Apenas valores pares são permitidos")
      fimse
   fimenquanto

   Cont <- 1
   enquanto (Cont <= 6) faca
      escreval ("Digite um valor para o conjunto B")
      leia (aux)
      Par <- aux % 2
      se (Par = 1) entao
         B[Cont] <- aux
         Cont <- Cont + 1
      senao
         escreval ("Apenas valores ímpares são permitidos")
      fimse
   fimenquanto
   
   aux <- 1
   para Cont de 1 ate 12 passo 1 faca
        se (Cont <= 6) entao
           C[Cont] <- A[Cont]
        senao
             C[Cont] <- B[aux]
             aux <- aux + 1
        fimse
   fimpara
   
   para Cont de 1 ate 12 passo 1 faca
        escreval ("Conjunto C:", C[Cont])
   fimpara
   



Fimalgoritmo