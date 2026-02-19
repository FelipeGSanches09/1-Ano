Algoritmo "Semnome"
Var
   semaforos: vetor[1..5] de inteiro
   cont: inteiro
Inicio
   cont <- 1
   enquanto (cont <= 5) faca
      escreval("Informe o estado do semáforo ", cont, " (vermelho=0, amarelo=1, verde=2):")
      leia(semaforos[cont])
      se ((semaforos[cont] <> 0) e (semaforos[cont] <> 1) e (semaforos[cont] <> 2)) entao
         escreval ("Digite um número válido")
      senao
         cont <- cont+1
      fimse
   fimenquanto

   para cont de 1 ate 5 faca
      se (semaforos[cont] = 2) entao
         escreval("Semáforo ", cont, ": Áudio - Agora você pode atravessar!")
      senao
         se (semaforos[cont] = 1) entao
            escreval("Semáforo ", cont, ": Áudio - Não atravesse, semáforo está amarelo!")
         senao
            se (semaforos[cont] = 0) entao
               escreval("Semáforo ", cont, ": Áudio - Atenção, semáforo está vermelho!")
            fimse
         fimse
      fimse
   fimpara
Fimalgoritmo