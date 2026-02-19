Algoritmo "semnome"
Var
   A : vetor [1..6] de inteiro
   B : vetor [1..6] de inteiro
   C : vetor [1..6] de inteiro
   D : vetor [1..6] de inteiro
   Cont : inteiro
   x : inteiro
Inicio
   para Cont de 1 ate 6 passo 1 faca
      escreval ("Digite um valor para o conjunto A")
      leia (A[Cont])
   fimpara
   
   para Cont de 1 ate 6 passo 1 faca
      escreval ("Digite um valor para o conjunto B")
      leia (B[Cont])
   fimpara
   
   x<-1
   para Cont de 1 ate 6 passo 2 faca
        C[x] <- A[Cont]
        x <- x+1
   fimpara
   
   para Cont de 1 ate 6 passo 2 faca
        C[x] <- B[Cont]
        x <- x+1
   fimpara
   
   x<-1
   para Cont de 2 ate 6 passo 2 faca
        D[x] <- A[Cont]
        x <- x+1
   fimpara

   para Cont de 2 ate 6 passo 2 faca
        D[x] <- B[Cont]
        x <- x+1
   fimpara
   
   escreval ("")
   para Cont de 1 ate 6 passo 1 faca
        escreval ("Conjunto C", C[Cont])
   fimpara
   
   escreval ("")
   para Cont de 1 ate 6 passo 1 faca
        escreval ("Conjunto D", D[Cont])
   fimpara

Fimalgoritmo