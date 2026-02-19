Algoritmo "semnome"

Var
   A : inteiro
   B : inteiro              //Variáveis iniciais
   C : inteiro
   D : inteiro
   A_B : inteiro
   A_C : inteiro
   A_D : inteiro            //Variáveis das adições
   B_C : inteiro
   B_D : inteiro
   C_D : inteiro
   A__B : inteiro
   A__C : inteiro
   A__D : inteiro           //Variáveis das multiplicações
   B__C : inteiro
   B__D : inteiro
   C__D : inteiro
   
   
Inicio
      escreval ("Digite um número para ser A:")
      leia (A)
      escreval ("Digite um número para ser B:")
      leia (B)
      escreval ("Digite um número para ser C:")
      leia (C)
      escreval ("Digite um número para ser D:")
      leia (D)
      A_B <- A+B
      A_C <- A+C
      A_D <- A+D           //Espaço reservado para operações com somas
      B_C <- B+C
      B_D <- B+D
      C_D <- C+D
      escreval ("Resultado entre a soma de A e B:" , A_B)
      escreval ("Resultado entre a soma de A e C:" , A_C)
      escreval ("Resultado entre a soma de A e D:" , A_D)
      escreval ("Resultado entre a soma de B e C:" , B_C)
      escreval ("Resultado entre a soma de B e D:" , B_D)
      escreval ("Resultado entre a soma de C e D:" , C_D)
      A__B <- A*B
      A__C <- A*C
      A__D <- A*D
      B__C <- B*C
      B__D <- B*D
      C__D <- C*D
      escreval ("")
      escreval ("Resultado entre a multiplicação de A e B:" , A__B)
      escreval ("Resultado entre a multiplicação de A e C:" , A__C)
      escreval ("Resultado entre a multiplicação de A e D:" , A__D)
      escreval ("Resultado entre a multiplicação de B e C:" , B__C)
      escreval ("Resultado entre a multiplicação de B e D:" , B__D)
      escreval ("Resultado entre a multiplicação de C e D:" , C__D)

Fimalgoritmo