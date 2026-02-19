Algoritmo "semnome"

Var
   V_C_A : real
   V_C_B : real
   V_C_C : real
   V_B : real
   V_N : real
   V_V : real
   Q_E : real
   P_C_A : real
   P_C_B : real
   P_C_C : real
   P_V_B : real
   P_V_N : real
   P_V_V : real
   
Inicio
      escreval ("Digite a quantidade de votos para o canditato A:")
      leia (V_C_A)
      escreval ("Digite a quantidade de votos para o candidato B:")
      leia (V_C_B)
      escreval ("Digite a quantidade de votos para o candidato C:")
      leia (V_C_C)
      escreval ("Digite a quantidade de votos branco:")
      leia (V_B)
      escreval ("Digite a quantidade de votos nulo:")
      leia (V_N)
      V_V <- V_C_A+V_C_B+V_C_C
      Q_E <- V_C_A+V_C_B+V_C_C+V_B+V_N
      P_C_A <- (V_C_A/Q_E)*100
      P_C_B <- (V_C_B/Q_E)*100
      P_C_C <- (V_C_C/Q_E)*100
      P_V_B <- (V_B/Q_E)*100
      P_V_N <- (V_N/Q_E)*100
      P_V_V <- (V_V/Q_E)*100
      escreval
      escreval ("Quantidade de eleitores:" , Q_E)
      escreval ("Percentual de votos válidos:" , P_V_V)
      escreval ("Percentual de votos no candidato A:" , P_C_A)
      escreval ("Percentual de votos no candidato B:" , P_C_B)
      escreval ("Percentual de votos no candidato C:" , P_C_C)
      escreval ("Percentual de votos nulos:" , P_V_N)
      escreval ("Percentual de votos brancos:" , P_V_B)

Fimalgoritmo