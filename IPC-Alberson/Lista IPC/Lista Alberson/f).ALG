Algoritmo "semnome"

Var
   A : real
   B : real
   Aux : real

Inicio
      escreval ("Digite um número para ser A:")
      leia (A)
      escreval("Digite um número para ser B:")
      leia (B)
      Aux <- A
      A <- B
      B <- Aux
      escreval ("Invertendo os valores das duas letras.")
      escreval ("A=", A)
      escreval ("B=", B)

Fimalgoritmo