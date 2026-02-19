Algoritmo "semnome"
Var

   a :vetor [1..3] de real
   b :vetor [1..3] de real
   c :vetor [1..6] de real
   d :vetor [1..6] de real
   x : inteiro
   aux:inteiro
Inicio
   para aux de 1 ate 6 faca
      se (aux=1)       entao
         para x de 1 ate 3 faca

            escreval("Digite um valor de seu agrado ")
            leia(a[x])

         fimpara

         para x de 1 ate 3 faca

            escreval("Digite um valor ")
            leia(b[x])

         fimpara
      fimse
      se (aux<=3) entao

         c[aux]<- a [aux]
         x<-1
         d [1]<- a [1]
         d [3]<- a [2]
         d [5]<- a [3]
      senao

         c[aux] <- b[x]
         x<-x+1
         d [2]<- b [1]
         d [4]<- b [2]
         d [6]<- b [3]

      fimse


      escreval ("C =", c[aux])

   fimpara

   escreval("")

   para x de 1 ate 6 faca
      escreval ("D =", d[x])
   fimpara


Fimalgoritmo