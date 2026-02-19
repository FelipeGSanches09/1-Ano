Algoritmo "semnome"
Var
   nome_time: vetor [1..4] de caracter
   PONTOSTURNO: vetor [1..2,1..4] de inteiro
   totalpo: vetor [1..4] de inteiro
   cont1,cont2,aux_po : inteiro
   aux_ti : caractere
Inicio


   para cont2 de 1 ate 4 faca
      escreval("Digite o nome de 4 ")
      leia(nome_time[cont2])
      totalpo[cont2] <- 0
   fimpara

   para cont1 de 1 ate 2 faca
      para cont2 de 1 ate 4 faca
         escreval("Digite o ponto do turno do: ",nome_time[cont2])
         leia(PONTOSTURNO[cont1,cont2])
         totalpo[cont2]<-totalpo[cont2]+PONTOSTURNO[cont1,cont2]
      fimpara
   fimpara


   para cont1 de 1 ate 3 faca
      para cont2 de cont1 + 1 ate 4 faca
         se (totalpo[cont1]>totalpo[cont2]) entao


            aux_po <- totalpo[cont1]
            totalpo[cont1]<-totalpo[cont2]
            totalpo[cont2]<- aux_po


            aux_ti <- nome_time[cont1]
            nome_time[cont1]<-nome_time[cont2]
            nome_time[cont2]<- aux_ti

         fimse
      fimpara
   fimpara

   para cont1 de 1 ate 4 faca
      escreval (nome_time[cont1])
   fimpara


Fimalgoritmo