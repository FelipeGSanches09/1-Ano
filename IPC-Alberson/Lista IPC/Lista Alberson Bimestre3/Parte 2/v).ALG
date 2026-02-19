Algoritmo "semnome"
Var
   A : vetor [1..5,1..5] de inteiro
   B : vetor [1..5,1..5] de inteiro
   C : vetor [1..4,1..5] de inteiro
   cont1, cont2, ver1 : inteiro
Inicio

   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 5 passo 1 faca
         repita
            escreval ("Digite um número para o Conjunto A")
            leia (A[cont1,cont2])
            ver1 <- A[cont1,cont2] % 3
            ver2 <- A[cont1,cont2] % 4
            se (ver1 = 0) entao
               escreval ("Apenas valores não divisíveis por 3 são permitidos")
            fimse
         ate (ver1 = 1)
      fimpara
   fimpara


   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 5 passo 1 faca
         repita
            escreval ("Digite um número para o Conjunto B")
            leia (B[cont1,cont2])
            ver1 <- B[cont1,cont2] % 5
            ver2 <- B[cont1,cont2] % 6
            se (ver1 = 0) entao
               escreval ("Apenas valores não divisíveis por 6 são permitidos")
            fimse
         ate ((ver1 = 1)
      fimpara
   fimpara

   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 4 passo 1 faca
         C[cont1,cont2] <- A[cont1,cont2] + B[cont1,cont2]
      fimpara
   fimpara

   escreval ("Conjunto C com a soma dos Conjuntos A e B")
   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 4 passo 1 faca
         escreval ("Linha:", cont1, " Coluna:", cont2)
         escreval (C[cont1,cont2])
      fimpara
   fimpara


Fimalgoritmo