Algoritmo "semnome"
Var
   A : vetor [1..4,1..5] de inteiro
   B : vetor [1..4,1..5] de inteiro
   C : vetor [1..4,1..5] de inteiro
   cont1, cont2, ver1, ver2 : inteiro
Inicio

   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 4 passo 1 faca
         repita
            escreval ("Digite um número para o Conjunto A")
            leia (A[cont1,cont2])
            ver1 <- A[cont1,cont2] % 3
            ver2 <- A[cont1,cont2] % 4
            se ((ver1 = 1) ou (ver2 = 1)) entao
               escreval ("Apenas valores divisíveis por 3 e 4 são permitidos")
            fimse
         ate ((ver1 = 0) e (ver2 = 0))
      fimpara
   fimpara


   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 4 passo 1 faca
         repita
            escreval ("Digite um número para o Conjunto B")
            leia (B[cont1,cont2])
            ver1 <- B[cont1,cont2] % 5
            ver2 <- B[cont1,cont2] % 6
            se ((ver1 = 1) e (ver2 = 1)) entao
               escreval ("Apenas valores divisíveis por 5 ou 6 são permitidos")
            fimse
         ate ((ver1 = 0) ou (ver2 = 0))
      fimpara
   fimpara

   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 4 passo 1 faca
         C[cont1,cont2] <- A[cont1,cont2] - B[cont1,cont2]
      fimpara
   fimpara

   escreval ("Conjunto C com a subtração dos Conjuntos A e B")
   para cont2 de 1 ate 5 passo 1 faca
      para cont1 de 1 ate 4 passo 1 faca
         escreval ("Linha:", cont1, " Coluna:", cont2)
         escreval (C[cont1,cont2])
      fimpara
   fimpara


Fimalgoritmo
