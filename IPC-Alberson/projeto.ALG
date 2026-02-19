Algoritmo "semnome"
Var
   nome_time,class: vetor [1..4] de caracter
   PONTOSTURNO: vetor [1..2,1..4] de inteiro
   totalpo,menor: vetor [1..4] de inteiro
   cont1,cont2,aux1 : inteiro
   duplicado:caracter
Inicio
   para cont1 de 1 ate 4 faca
      repita
         escreval("Digite o nome do time: ", cont1)
         leia(nome_time[cont1])
         duplicado <- "falso"
         se (cont1 > 1) entao
            para cont2 de 1 ate cont1 - 1 faca
               se (nome_time[cont1] = nome_time[cont2]) entao
                  duplicado <- "verdadeiro"
               fimse
            fimpara
         fimse
      ate (duplicado = "falso")
   fimpara
   para cont1 de 1 ate 2 faca
      para cont2 de 1 ate 4 faca
         escreval("Digite o ponto do turno ",cont1," do time: ",nome_time[cont2])
         leia(PONTOSTURNO[cont1,cont2])
         totalpo[cont2]<-totalpo[cont2]+PONTOSTURNO[cont1,cont2]
      fimpara
   fimpara
   para cont1 de 1 ate 4 faca
      aux1 <- 1
      para cont2 de 1 ate 4 faca
         se(totalpo[cont1] = totalpo[cont2] )entao
            se (PONTOSTURNO[2,cont1] < PONTOSTURNO[2,cont2]) entao
               aux1<-aux1+1
            senao
               se (PONTOSTURNO[1,cont1] < PONTOSTURNO[1,cont2]) entao
                  aux1<-aux1+1
               fimse
            fimse
         senao
            se (totalpo[cont1] < totalpo[cont2]) entao
               aux1 <- aux1 + 1
            fimse
         fimse
      fimpara
      enquanto (menor[aux1] <> 0) faca
         aux1<- aux1 + 1
      fimenquanto
      menor[aux1] <- cont1
   fimpara
   para cont1 de 1 ate 4 faca
      escreval("O time que ficou em ", cont1, "ª é o ", nome_time[menor[cont1]])
   fimpara
   escreval("")
   para cont1 de 1 ate 4 faca
      escreval("Pontuação final do time ", nome_time[cont1], ": ", totalpo[cont1])
   fimpara
   escreval("")
   para cont1 de 1 ate 2 faca
      para cont2 de 1 ate 4 faca
         escreval("A pontuação do time:",nome_time[cont2]," no turno: ",cont1, " foi de:",PONTOSTURNO[cont1,cont2])
      fimpara
   fimpara
Fimalgoritmo