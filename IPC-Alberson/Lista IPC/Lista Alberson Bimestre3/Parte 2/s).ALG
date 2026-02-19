Algoritmo "semnome"
Var
   A : vetor [1..5,1..6] de inteiro
   B : vetor [1..5,1..6] de inteiro
   C : vetor [1..5,1..6] de inteiro
   cont1, cont2, ver : inteiro
Inicio
   cont1 <- 1
   para cont2 de 1 ate 6 passo 1 faca
      para cont1 de 1 ate 5 passo 1 faca
         repita
            escreval ("Digite um número para o Conjunto A")
            leia (A[cont1,cont2])
            ver <- A[cont1,cont2] % 2
            se (ver = 1) entao
               escreval ("Apenas valores pares são permitidos")
            fimse
         ate (ver = 0)
      fimpara
   fimpara

  cont1 <- 1
   para cont2 de 1 ate 6 passo 1 faca
      para cont1 de 1 ate 5 passo 1 faca
         repita
            escreval ("Digite um número para o Conjunto B")
            leia (B[cont1,cont2])
            ver <- B[cont1,cont2] % 2
            se (ver = 0) entao
               escreval ("Apenas valores ímpares são permitidos")
            fimse
         ate (ver = 1)
      fimpara
   fimpara

   para cont2 de 1 ate 6 passo 1 faca
      para cont1 de 1 ate 5 passo 1 faca
         C[cont1,cont2] <- A[cont1,cont2] + B[cont1,cont2]
      fimpara
   fimpara

   escreval ("Conjunto C com a soma dos Conjuntos A e B")
   para cont2 de 1 ate 6 passo 1 faca
      para cont1 de 1 ate 5 passo 1 faca
         escreval ("Linha:", cont1, " Coluna:", cont2)
         escreval (C[cont1,cont2])
      fimpara
   fimpara


Fimalgoritmo