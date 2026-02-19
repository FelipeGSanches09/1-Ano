Algoritmo "semnome"

Var
   Va : real
   Ta : real
   t : real
   Pr : real


Inicio
      escreval ("Digite o valor da prestação:")
      leia (Va)
      escreval ("Digite a taxa de juros em porcentagem do atraso da prestação:")
      leia (Ta)
      escreval ("Digite o tempo de atraso em dias:")
      leia (t)
      Pr <- Va+(Va*(Ta/100)*t)
      escreval ("O valor da prestação com atraso é:")
      escreval (Pr)



Fimalgoritmo