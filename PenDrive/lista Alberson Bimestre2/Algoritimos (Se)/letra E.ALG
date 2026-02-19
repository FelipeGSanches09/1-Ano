Algoritmo "semnome"
Var
   A : real
   B : real
   C : real
   Delta : real
   X1 : real
   X2 : real


Inicio
   escreval ("Digite o primeiro núemro da equação de segundo grau")
   leia (A)
   escreval ("Digite o segundo núemro da equação de segundo grau")
   leia (B)
   escreval ("Digite o terceiro núemro da equação de segundo grau")
   leia (C)
   se ((A=0)ou (B=0) ou (C=0)) entao
      escreval ("O número não pode ser 0")
   Fimse

   Delta <- B*B-4*A*C

   se (Delta>0) entao
      X1<- (B*(-1)+Delta^(1/2))/(2*A)
      X2<- (B*(-1)-Delta^(1/2))/(2*A)
      escreva ("O valor de X é:", X1)
      escreval (" e", X2)
   senao
      se(Delta=0) entao
         X1<- (B*(-1)+Delta^(1/2))/(2*A)
         escreval ("O valor de X é:", X1)
      senao
           escreval ("O resultado não existe.")
        Fimse
   Fimse


Fimalgoritmo
